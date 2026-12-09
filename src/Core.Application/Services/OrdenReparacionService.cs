using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Abstractions.Security;
using Core.Application.Common;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface IOrdenReparacionService
{
    Task<IReadOnlyList<OrdenReparacionDto>> ListAsync(CancellationToken ct = default);

    Task<OrdenReparacionDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<OrdenReparacionDto> CreateAsync(CreateOrdenReparacionRequest request, CancellationToken ct = default);

    Task<OrdenReparacionDto> CambiarEstadoAsync(Guid id, EstadoOrdenRequest request, CancellationToken ct = default);

    Task<OrdenReparacionDto> AnularAsync(Guid id, AnularOrdenRequest request, CancellationToken ct = default);

    Task<OrdenReparacionDto> EntregarAsync(Guid id, EntregarOrdenRequest request, CancellationToken ct = default);

    Task<ConsumoMaterialDto> ConsumirAsync(Guid id, ConsumirMaterialRequest request, CancellationToken ct = default);
}

public sealed class OrdenReparacionService : IOrdenReparacionService
{
    private readonly IOrdenReparacionRepository _ordenes;
    private readonly IConsumoMaterialRepository _consumos;
    private readonly IInventarioRepository _inventario;
    private readonly ITransformadorRepository _transformadores;
    private readonly IClienteRepository _clientes;
    private readonly IUsuarioRepository _usuarios;
    private readonly ICurrentUser _currentUser;
    private readonly IMaterialRepository _materiales;
    private readonly IUnitOfWork _unitOfWork;

    public OrdenReparacionService(
        IOrdenReparacionRepository ordenes,
        IConsumoMaterialRepository consumos,
        IInventarioRepository inventario,
        ITransformadorRepository transformadores,
        IClienteRepository clientes,
        IUsuarioRepository usuarios,
        ICurrentUser currentUser,
        IMaterialRepository materiales,
        IUnitOfWork unitOfWork)
    {
        _ordenes = ordenes;
        _consumos = consumos;
        _inventario = inventario;
        _transformadores = transformadores;
        _clientes = clientes;
        _usuarios = usuarios;
        _currentUser = currentUser;
        _materiales = materiales;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<OrdenReparacionDto>> ListAsync(CancellationToken ct = default)
    {
        var ordenes = await _ordenes.ListAsync(ct);

        // El técnico solo ve las órdenes que tiene asignadas.
        if (_currentUser.Rol == RolUsuario.Tecnico)
        {
            var usuarioId = _currentUser.RequeridoId();
            ordenes = ordenes.Where(orden => orden.TecnicoId == usuarioId).ToList();
        }

        return ordenes.Select(Map).ToList();
    }

    public async Task<OrdenReparacionDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var orden = await ObtenerAsync(id, ct);

        ValidarOwnership(orden);

        return Map(orden);
    }

    public async Task<OrdenReparacionDto> CreateAsync(
        CreateOrdenReparacionRequest request,
        CancellationToken ct = default)
    {
        Guard.NotEmpty(request.TransformadorId, "TransformadorId", "El transformador es obligatorio.");
        Guard.NotEmpty(request.ClienteId, "ClienteId", "El cliente es obligatorio.");
        Guard.NotEmpty(request.TecnicoId, "TecnicoId", "El técnico es obligatorio.");
        ValidarCostoEstimado(request.CostoEstimadoUsd);

        var motivoIngreso = NormalizarMotivoIngreso(request.MotivoIngreso);

        var transformador = await _transformadores.GetByIdAsync(request.TransformadorId, ct)
            ?? throw new NotFoundException("Transformador", request.TransformadorId);

        if (transformador.IsDeleted)
        {
            throw new NotFoundException("Transformador", request.TransformadorId);
        }

        var cliente = await _clientes.GetByIdAsync(request.ClienteId, ct)
            ?? throw new NotFoundException("Cliente", request.ClienteId);

        if (cliente.IsDeleted)
        {
            throw new NotFoundException("Cliente", request.ClienteId);
        }

        var tecnico = await _usuarios.GetByIdAsync(request.TecnicoId, ct)
            ?? throw new NotFoundException("Usuario", request.TecnicoId);

        if (tecnico.IsDeleted)
        {
            throw new NotFoundException("Usuario", request.TecnicoId);
        }

        if (tecnico.Rol != RolUsuario.Tecnico)
        {
            throw new BusinessRuleException(
                "El usuario asignado a la orden debe tener el rol 'Tecnico'.");
        }

        if (await _ordenes.TieneOrdenActivaAsync(transformador.Id, ct))
        {
            throw new ConflictException(
                $"El transformador '{transformador.NumeroSerie}' ya tiene una orden de reparación activa.");
        }

        var orden = new OrdenReparacion
        {
            NumeroOrden = await SiguienteNumeroOrdenAsync(ct),
            TransformadorId = transformador.Id,
            ClienteId = cliente.Id,
            TecnicoId = tecnico.Id,
            FechaRecepcion = DateTime.UtcNow,
            MotivoIngreso = motivoIngreso,
            Estado = EstadoOrden.Recibido,
            CostoEstimadoUsd = request.CostoEstimadoUsd,
            CostoRealUsd = 0m,
            Transformador = transformador,
            Cliente = cliente,
            Tecnico = tecnico
        };

        await _ordenes.AddAsync(orden, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Map(orden);
    }

    public async Task<OrdenReparacionDto> CambiarEstadoAsync(
        Guid id,
        EstadoOrdenRequest request,
        CancellationToken ct = default)
    {
        var orden = await ObtenerAsync(id, ct);

        ValidarOwnership(orden);

        Guard.Defined(request.Estado, "Estado", "El estado de la orden no es válido.");

        if (request.Estado is EstadoOrden.Entregado or EstadoOrden.Anulada)
        {
            throw new BusinessRuleException(
                "La entrega y la anulación tienen operaciones propias; use EntregarAsync o AnularAsync.");
        }

        orden.Transicionar(request.Estado);

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(orden);
    }

    public async Task<OrdenReparacionDto> AnularAsync(
        Guid id,
        AnularOrdenRequest request,
        CancellationToken ct = default)
    {
        var orden = await ObtenerAsync(id, ct);

        Guard.Required(request.Motivo, "Motivo", "El motivo de anulación es obligatorio.");

        var motivo = request.Motivo!.Trim();
        Guard.MaxLength(motivo, 500, "Motivo", "El motivo de anulación no puede superar los 500 caracteres.");

        orden.Anular(motivo);

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(orden);
    }

    public async Task<OrdenReparacionDto> EntregarAsync(
        Guid id,
        EntregarOrdenRequest request,
        CancellationToken ct = default)
    {
        var orden = await ObtenerAsync(id, ct);

        Guard.Required(request.PersonaRetira, "PersonaRetira", "La persona que retira es obligatoria.");
        Guard.Required(
            request.DocumentoPersonaRetira,
            "DocumentoPersonaRetira",
            "El documento de la persona que retira es obligatorio.");

        var personaRetira = request.PersonaRetira!.Trim();
        var documento = request.DocumentoPersonaRetira!.Trim();
        var observaciones = NormalizarObservaciones(request.Observaciones);

        Guard.MaxLength(personaRetira, 150, "PersonaRetira", "La persona que retira no puede superar los 150 caracteres.");
        Guard.MaxLength(documento, 40, "DocumentoPersonaRetira", "El documento no puede superar los 40 caracteres.");

        orden.Entregar(personaRetira, documento, observaciones);

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(orden);
    }

    public async Task<ConsumoMaterialDto> ConsumirAsync(
        Guid id,
        ConsumirMaterialRequest request,
        CancellationToken ct = default)
    {
        Guard.NotEmpty(request.MaterialId, "MaterialId", "El material es obligatorio.");
        Guard.Positive(request.Cantidad, "Cantidad", "La cantidad consumida debe ser mayor que cero.");

        var orden = await _ordenes.GetByIdConConsumosAsync(id, ct)
            ?? throw new NotFoundException("Orden de reparación", id);

        ValidarOwnership(orden);

        if (orden.Estado != EstadoOrden.EnReparacion)
        {
            throw new BusinessRuleException(
                $"Solo se pueden consumir materiales con la orden en estado 'EnReparacion'. Estado actual: '{orden.Estado}'.");
        }

        var material = await _materiales.GetByIdAsync(request.MaterialId, ct)
            ?? throw new NotFoundException("Material", request.MaterialId);

        if (material.IsDeleted)
        {
            throw new NotFoundException("Material", request.MaterialId);
        }

        if (material.StockActual < request.Cantidad)
        {
            throw new ConflictException(
                $"Stock insuficiente para '{material.Nombre}'. Disponible: {material.StockActual:0.###}, solicitado: {request.Cantidad:0.###}.");
        }

        var usuarioId = _currentUser.RequeridoId();

        var consumo = ConsumoMaterial.Crear(
            orden.Id,
            material.Id,
            request.Cantidad,
            material.CostoUnitarioUsd);

        consumo.Material = material;

        await _consumos.AddAsync(consumo, ct);

        // El mismo SaveChanges confirma consumo, Kardex, stock y costo real de la orden.
        await _inventario.RegistrarMovimientoAtomicoAsync(
            material.Id,
            TipoMovimiento.Salida,
            MotivoMovimiento.ConsumoReparacion,
            request.Cantidad,
            material.CostoUnitarioUsd,
            usuarioId,
            ordenCompraId: null,
            ordenReparacionId: orden.Id,
            $"Consumo de la orden {orden.NumeroOrden}",
            ct);

        orden.CostoRealUsd += consumo.SubtotalUsd;

        await _unitOfWork.SaveChangesAsync(ct);

        return MapConsumo(consumo, material);
    }

    private async Task<OrdenReparacion> ObtenerAsync(Guid id, CancellationToken ct)
        => await _ordenes.GetByIdAsync(id, ct)
           ?? throw new NotFoundException("Orden de reparación", id);

    /// <summary>
    /// RBAC contextual: un técnico solo puede operar las órdenes que tiene asignadas.
    /// </summary>
    private void ValidarOwnership(OrdenReparacion orden)
    {
        if (_currentUser.Rol == RolUsuario.Tecnico
            && orden.TecnicoId != _currentUser.RequeridoId())
        {
            throw new ForbiddenException(
                "No puede operar una orden de reparación asignada a otro técnico.");
        }
    }

    /// <summary>
    /// La secuencia PostgreSQL es responsabilidad de la capa de persistencia; mientras no se
    /// exponga en <see cref="IOrdenReparacionRepository"/>, el número se calcula aquí tomando el
    /// máximo del año actual. El índice único de NumeroOrden actúa como red de seguridad.
    /// </summary>
    private async Task<string> SiguienteNumeroOrdenAsync(CancellationToken ct)
    {
        var prefijo = $"OR-{DateTime.UtcNow.Year}-";
        var ordenes = await _ordenes.ListAsync(ct);
        var maximo = 0;

        foreach (var orden in ordenes)
        {
            if (orden.NumeroOrden.StartsWith(prefijo, StringComparison.Ordinal)
                && int.TryParse(orden.NumeroOrden[prefijo.Length..], out var numero)
                && numero > maximo)
            {
                maximo = numero;
            }
        }

        return $"{prefijo}{maximo + 1:D6}";
    }

    private static string NormalizarMotivoIngreso(string? motivoIngreso)
    {
        Guard.Required(motivoIngreso, "MotivoIngreso", "El motivo de ingreso es obligatorio.");

        var normalizado = motivoIngreso!.Trim();
        Guard.MaxLength(normalizado, 500, "MotivoIngreso", "El motivo de ingreso no puede superar los 500 caracteres.");

        return normalizado;
    }

    private static void ValidarCostoEstimado(decimal? costoEstimadoUsd)
    {
        if (costoEstimadoUsd.HasValue)
        {
            Guard.NotNegative(
                costoEstimadoUsd.Value,
                "CostoEstimadoUsd",
                "El costo estimado no puede ser negativo.");
        }
    }

    private static string? NormalizarObservaciones(string? observaciones)
    {
        if (string.IsNullOrWhiteSpace(observaciones))
        {
            return null;
        }

        var normalizadas = observaciones.Trim();
        Guard.MaxLength(
            normalizadas,
            1000,
            "Observaciones",
            "Las observaciones no pueden superar los 1000 caracteres.");

        return normalizadas;
    }

    private static OrdenReparacionDto Map(OrdenReparacion orden) => new(
        orden.Id,
        orden.NumeroOrden,
        orden.TransformadorId,
        orden.Transformador?.NumeroSerie ?? string.Empty,
        orden.ClienteId,
        orden.Cliente?.NombreRazonSocial ?? string.Empty,
        orden.TecnicoId,
        orden.Tecnico?.Nombre ?? string.Empty,
        orden.FechaRecepcion,
        orden.FechaEntrega,
        orden.MotivoIngreso,
        orden.Diagnostico,
        orden.Estado,
        orden.CostoEstimadoUsd,
        orden.CostoRealUsd,
        orden.PersonaRetira,
        orden.DocumentoPersonaRetira,
        orden.ObservacionesEntrega,
        orden.MotivoAnulacion);

    private static ConsumoMaterialDto MapConsumo(ConsumoMaterial consumo, Material material) => new(
        consumo.Id,
        consumo.MaterialId,
        material.Sku,
        material.Nombre,
        consumo.Cantidad,
        consumo.CostoUnitarioUsd,
        consumo.SubtotalUsd,
        consumo.Devuelto);
}
