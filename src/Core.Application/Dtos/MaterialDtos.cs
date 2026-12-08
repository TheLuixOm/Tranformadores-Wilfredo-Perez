using Core.Domain.Enums;

namespace Core.Application.Dtos;

public sealed record MaterialDto(
    Guid Id,
    string Sku,
    string Nombre,
    Guid CategoriaId,
    UnidadMedida UnidadMedida,
    decimal CostoUnitarioUsd,
    decimal StockActual,
    decimal StockMinimo,
    decimal? NivelPrecaucion,
    decimal? StockMaximo,
    bool IsDeleted);

public sealed record CreateMaterialRequest(
    string Sku,
    string Nombre,
    Guid CategoriaId,
    UnidadMedida UnidadMedida,
    decimal CostoUnitarioUsd,
    decimal StockMinimo,
    decimal? NivelPrecaucion = null,
    decimal? StockMaximo = null);

public sealed record UpdateMaterialRequest(
    string Sku,
    string Nombre,
    Guid CategoriaId,
    UnidadMedida UnidadMedida,
    decimal CostoUnitarioUsd,
    decimal StockMinimo,
    decimal? NivelPrecaucion = null,
    decimal? StockMaximo = null);
