using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Common;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface IInventarioService
{
    Task<IReadOnlyList<MovimientoInventarioDto>> GetKardexAsync(Guid materialId, CancellationToken ct = default);

    Task<MovimientoInventarioDto> RegistrarEntradaAsync(RegistrarEntradaRequest request, CancellationToken ct = default);

    Task<MovimientoInventarioDto> RegistrarSalidaAsync(RegistrarMovimientoRequest request, CancellationToken ct = default);

    Task<MovimientoInventarioDto> RegistrarAjusteAsync(RegistrarAjusteRequest request, CancellationToken ct = default);

    Task<ConsumoMaterialDto> RegistrarConsumoAsync(RegistrarConsumoRequest request, CancellationToken ct = default);
}

public sealed class InventarioService : IInventarioService
{
    private readonly IInventarioRepository _inventario;
    private readonly IMaterialRepository _materiales;
    private readonly IUsuarioRepository _usuarios;
    private readonly IOrdenReparacionService _ordenes;
    private readonly IUnitOfWork _unitOfWork;

    public InventarioService(
        IInventarioRepository inventario,
        IMaterialRepository materiales,
        IUsuarioRepository usuarios,
        IOrdenReparacionService ordenes,
        IUnitOfWork unitOfWork)
    {
        _inventario = inventario;
        _materiales = materiales;
        _usuarios = usuarios;
        _ordenes = ordenes;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MovimientoInventarioDto>> GetKardexAsync(
        Guid materialId,
        CancellationToken ct = default)
    {
        await ObtenerMaterialActivoAsync(materialId, ct);

        var movimientos = await _inventario.GetKardexAsync(materialId, ct);

        return movimientos.Select(Map).ToList();
    }

    public async Task<MovimientoInventarioDto> RegistrarEntradaAsync(
        RegistrarEntradaRequest request,
        CancellationToken ct = default)
    {
        Guard.NotEmpty(request.MaterialId, "MaterialId", "El material es obligatorio.");
        Guard.Positive(request.Cantidad, "Cantidad", "La cantidad debe ser mayor que cero.");
        Guard.NotNegative(
            request.CostoUnitarioUsd,
            "CostoUnitarioUsd",
            "El costo unitario no puede ser negativo.");

        var referencia = NormalizarReferencia(request.Referencia);
        var material = await ObtenerMaterialActivoAsync(request.MaterialId, ct);
        var usuario = await SistemaUsuario.ObtenerAdminAsync(_usuarios, ct);

        var movimiento = await _inventario.RegistrarMovimientoAtomicoAsync(
            material.Id,
            TipoMovimiento.Entrada,
            MotivoMovimiento.Compra,
            request.Cantidad,
            request.CostoUnitarioUsd,
            usuario.Id,
            ordenCompraId: null,
            ordenReparacionId: null,
            referencia,
            ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(movimiento, material);
    }

    public async Task<MovimientoInventarioDto> RegistrarSalidaAsync(
        RegistrarMovimientoRequest request,
        CancellationToken ct = default)
    {
        Guard.NotEmpty(request.MaterialId, "MaterialId", "El material es obligatorio.");
        Guard.Positive(request.Cantidad, "Cantidad", "La cantidad debe ser mayor que cero.");

        var referencia = NormalizarReferencia(request.Referencia);
        var material = await ObtenerMaterialActivoAsync(request.MaterialId, ct);

        ValidarStockSuficiente(material, request.Cantidad);

        var usuario = await SistemaUsuario.ObtenerAdminAsync(_usuarios, ct);

        var movimiento = await _inventario.RegistrarMovimientoAtomicoAsync(
            material.Id,
            TipoMovimiento.Salida,
            MotivoMovimiento.Otro,
            request.Cantidad,
            material.CostoUnitarioUsd,
            usuario.Id,
            ordenCompraId: null,
            ordenReparacionId: null,
            referencia,
            ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(movimiento, material);
    }

    public async Task<MovimientoInventarioDto> RegistrarAjusteAsync(
        RegistrarAjusteRequest request,
        CancellationToken ct = default)
    {
        Guard.NotEmpty(request.MaterialId, "MaterialId", "El material es obligatorio.");
        Guard.Positive(request.Cantidad, "Cantidad", "La cantidad debe ser mayor que cero.");

        if (request.Tipo is not (TipoMovimiento.AjustePositivo or TipoMovimiento.AjusteNegativo))
        {
            throw new ValidationException(
                "Tipo",
                "El tipo de ajuste debe ser 'AjustePositivo' o 'AjusteNegativo'.");
        }

        var referencia = NormalizarReferencia(request.Referencia);
        var material = await ObtenerMaterialActivoAsync(request.MaterialId, ct);

        if (request.Tipo == TipoMovimiento.AjusteNegativo)
        {
            ValidarStockSuficiente(material, request.Cantidad);
        }

        var usuario = await SistemaUsuario.ObtenerAdminAsync(_usuarios, ct);

        var movimiento = await _inventario.RegistrarMovimientoAtomicoAsync(
            material.Id,
            request.Tipo,
            MotivoMovimiento.Ajuste,
            request.Cantidad,
            material.CostoUnitarioUsd,
            usuario.Id,
            ordenCompraId: null,
            ordenReparacionId: null,
            referencia,
            ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(movimiento, material);
    }

    /// <summary>
    /// Consumo desde el inventario: delega en la orden para que la regla
    /// "solo en EnReparacion", el Kardex y el costo real sigan teniendo un único dueño.
    /// </summary>
    public async Task<ConsumoMaterialDto> RegistrarConsumoAsync(
        RegistrarConsumoRequest request,
        CancellationToken ct = default)
    {
        Guard.NotEmpty(request.OrdenId, "OrdenId", "La orden de reparación es obligatoria.");
        Guard.NotEmpty(request.MaterialId, "MaterialId", "El material es obligatorio.");
        Guard.Positive(request.Cantidad, "Cantidad", "La cantidad consumida debe ser mayor que cero.");

        return await _ordenes.ConsumirAsync(
            request.OrdenId,
            new ConsumirMaterialRequest(request.MaterialId, request.Cantidad),
            ct);
    }

    private async Task<Material> ObtenerMaterialActivoAsync(Guid materialId, CancellationToken ct)
    {
        var material = await _materiales.GetByIdAsync(materialId, ct)
            ?? throw new NotFoundException("Material", materialId);

        if (material.IsDeleted)
        {
            throw new NotFoundException("Material", materialId);
        }

        return material;
    }

    private static void ValidarStockSuficiente(Material material, decimal cantidad)
    {
        if (material.StockActual < cantidad)
        {
            throw new ConflictException(
                $"Stock insuficiente para '{material.Nombre}'. Disponible: {material.StockActual:0.###}, solicitado: {cantidad:0.###}.");
        }
    }

    private static string? NormalizarReferencia(string? referencia)
    {
        if (string.IsNullOrWhiteSpace(referencia))
        {
            return null;
        }

        var normalizada = referencia.Trim();
        Guard.MaxLength(normalizada, 200, "Referencia", "La referencia no puede superar los 200 caracteres.");

        return normalizada;
    }

    private static MovimientoInventarioDto Map(MovimientoInventario movimiento) => new(
        movimiento.Id,
        movimiento.NumeroDocumento,
        movimiento.MaterialId,
        movimiento.Material?.Sku ?? string.Empty,
        movimiento.Material?.Nombre ?? string.Empty,
        movimiento.Tipo,
        movimiento.Motivo,
        movimiento.Cantidad,
        movimiento.CostoUnitarioUsd,
        movimiento.SaldoResultante,
        movimiento.Fecha,
        movimiento.Referencia);

    private static MovimientoInventarioDto Map(MovimientoInventario movimiento, Material material) => new(
        movimiento.Id,
        movimiento.NumeroDocumento,
        movimiento.MaterialId,
        material.Sku,
        material.Nombre,
        movimiento.Tipo,
        movimiento.Motivo,
        movimiento.Cantidad,
        movimiento.CostoUnitarioUsd,
        movimiento.SaldoResultante,
        movimiento.Fecha,
        movimiento.Referencia);
}
