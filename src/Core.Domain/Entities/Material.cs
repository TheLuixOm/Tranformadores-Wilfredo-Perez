using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class Material : BaseEntity
{
    public string Sku { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public Guid CategoriaId { get; set; }

    public UnidadMedida UnidadMedida { get; set; }

    public decimal CostoUnitarioUsd { get; set; }

    public decimal StockActual { get; set; }

    public decimal StockMinimo { get; set; }

    public decimal? NivelPrecaucion { get; set; }

    public decimal? StockMaximo { get; set; }

    public Categoria Categoria { get; set; } = null!;
}
