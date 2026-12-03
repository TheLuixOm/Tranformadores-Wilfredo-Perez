using Core.Domain.Enums;

namespace Core.Application.Dtos;

public sealed record OrdenReparacionDto(
    Guid Id,
    string NumeroOrden,
    Guid TransformadorId,
    string NumeroSerie,
    Guid ClienteId,
    string NombreCliente,
    Guid TecnicoId,
    string NombreTecnico,
    DateTime FechaRecepcion,
    DateTime? FechaEntrega,
    string MotivoIngreso,
    string? Diagnostico,
    EstadoOrden Estado,
    decimal? CostoEstimadoUsd,
    decimal CostoRealUsd,
    string? PersonaRetira,
    string? DocumentoPersonaRetira,
    string? ObservacionesEntrega,
    string? MotivoAnulacion);

public sealed record CreateOrdenReparacionRequest(
    Guid TransformadorId,
    Guid ClienteId,
    Guid TecnicoId,
    string MotivoIngreso,
    decimal? CostoEstimadoUsd = null);

public sealed record EstadoOrdenRequest(EstadoOrden Estado);

public sealed record AnularOrdenRequest(string Motivo);

public sealed record EntregarOrdenRequest(
    string PersonaRetira,
    string DocumentoPersonaRetira,
    string? Observaciones = null);

public sealed record ConsumirMaterialRequest(Guid MaterialId, decimal Cantidad);

public sealed record ConsumoMaterialDto(
    Guid Id,
    Guid MaterialId,
    string Sku,
    string NombreMaterial,
    decimal Cantidad,
    decimal CostoUnitarioUsd,
    decimal SubtotalUsd,
    bool Devuelto);
