using Core.Domain.Common;
using Core.Domain.Exceptions;

namespace Core.Domain.Entities;

public class ConsumoMaterial : BaseEntity
{
    public Guid OrdenReparacionId { get; set; }

    public Guid MaterialId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal CostoUnitarioUsd { get; set; }

    public decimal SubtotalUsd { get; set; }

    public bool Devuelto { get; set; }

    public OrdenReparacion OrdenReparacion { get; set; } = null!;

    public Material Material { get; set; } = null!;

    public static ConsumoMaterial Crear(
        Guid ordenReparacionId,
        Guid materialId,
        decimal cantidad,
        decimal costoUnitarioUsd)
    {
        if (cantidad <= 0)
        {
            throw new BusinessRuleException("La cantidad consumida debe ser mayor que cero.");
        }

        if (costoUnitarioUsd < 0)
        {
            throw new BusinessRuleException("El costo unitario no puede ser negativo.");
        }

        return new ConsumoMaterial
        {
            OrdenReparacionId = ordenReparacionId,
            MaterialId = materialId,
            Cantidad = cantidad,
            CostoUnitarioUsd = costoUnitarioUsd,
            SubtotalUsd = decimal.Round(cantidad * costoUnitarioUsd, 2, MidpointRounding.AwayFromZero)
        };
    }
}
