using Core.Domain.Enums;

namespace Core.Application.Dtos;

public sealed record MovimientoInventarioDto(
    Guid Id,
    string NumeroDocumento,
    Guid MaterialId,
    string Sku,
    string NombreMaterial,
    TipoMovimiento Tipo,
    MotivoMovimiento Motivo,
    decimal Cantidad,
    decimal CostoUnitarioUsd,
    decimal SaldoResultante,
    DateTime Fecha,
    string? Referencia);

public sealed record RegistrarMovimientoRequest(
    Guid MaterialId,
    decimal Cantidad,
    string? Referencia = null);

public sealed record RegistrarEntradaRequest(
    Guid MaterialId,
    decimal Cantidad,
    decimal CostoUnitarioUsd,
    string? Referencia = null);

public sealed record RegistrarAjusteRequest(
    Guid MaterialId,
    decimal Cantidad,
    TipoMovimiento Tipo,
    string? Referencia = null);

public sealed record RegistrarConsumoRequest(
    Guid OrdenId,
    Guid MaterialId,
    decimal Cantidad);
