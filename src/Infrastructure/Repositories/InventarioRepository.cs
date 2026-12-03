using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Exceptions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class InventarioRepository : IInventarioRepository
{
    private const string SecuenciaDocumento = "movimiento_documento_seq";

    private readonly AppDbContext _context;

    public InventarioRepository(AppDbContext context) => _context = context;

    /// <summary>
    /// Prepara el movimiento y el nuevo stock en el contexto. No guarda ni abre transacción:
    /// el <c>SaveChangesAsync</c> único de <c>IUnitOfWork</c> cierra todo de forma atómica.
    /// </summary>
    public async Task<MovimientoInventario> RegistrarMovimientoAtomicoAsync(
        Guid materialId,
        TipoMovimiento tipo,
        MotivoMovimiento motivo,
        decimal cantidad,
        decimal costoUnitarioUsd,
        Guid usuarioId,
        Guid? ordenCompraId,
        Guid? ordenReparacionId,
        string? referencia,
        CancellationToken ct = default)
    {
        if (cantidad <= 0)
        {
            throw new BusinessRuleException("La cantidad del movimiento debe ser mayor que cero.");
        }

        if (costoUnitarioUsd < 0)
        {
            throw new BusinessRuleException("El costo unitario no puede ser negativo.");
        }

        var material = await _context.Materiales
            .FirstOrDefaultAsync(m => m.Id == materialId, ct)
            ?? throw new NotFoundException("Material", materialId);

        var delta = tipo switch
        {
            TipoMovimiento.Entrada or TipoMovimiento.AjustePositivo => cantidad,
            TipoMovimiento.Salida or TipoMovimiento.AjusteNegativo => -cantidad,
            _ => throw new BusinessRuleException($"Tipo de movimiento no soportado: {tipo}.")
        };

        var saldoResultante = material.StockActual + delta;

        if (saldoResultante < 0)
        {
            throw new BusinessRuleException(
                $"Stock insuficiente para '{material.Nombre}'. Disponible: {material.StockActual:0.###}, solicitado: {cantidad:0.###}.");
        }

        var numeroDocumento = await SiguienteNumeroDocumentoAsync(ct);

        var movimiento = new MovimientoInventario
        {
            NumeroDocumento = numeroDocumento,
            MaterialId = material.Id,
            UsuarioId = usuarioId,
            Tipo = tipo,
            Motivo = motivo,
            Cantidad = cantidad,
            CostoUnitarioUsd = costoUnitarioUsd,
            SaldoResultante = saldoResultante,
            Fecha = DateTime.UtcNow,
            Referencia = referencia,
            OrdenCompraId = ordenCompraId,
            OrdenReparacionId = ordenReparacionId
        };

        material.StockActual = saldoResultante;
        await _context.MovimientosInventario.AddAsync(movimiento, ct);

        return movimiento;
    }

    public async Task<IReadOnlyList<MovimientoInventario>> GetKardexAsync(
        Guid materialId,
        CancellationToken ct = default)
        => await _context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Material)
            .Where(m => m.MaterialId == materialId)
            .OrderBy(m => m.Fecha)
            .ThenBy(m => m.NumeroDocumento)
            .ToListAsync(ct);

    private async Task<string> SiguienteNumeroDocumentoAsync(CancellationToken ct)
    {
        var siguiente = await _context.Database
            .SqlQueryRaw<long>($"SELECT nextval('{SecuenciaDocumento}') AS \"Value\"")
            .SingleAsync(ct);

        return $"MOV-{DateTime.UtcNow.Year}-{siguiente:D6}";
    }
}
