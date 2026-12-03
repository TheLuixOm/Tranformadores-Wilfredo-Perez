using Core.Domain.Common;

namespace Core.Domain.Entities;

public class DetalleOrdenCompra : BaseEntity
{
    public Guid OrdenCompraId { get; set; }

    public Guid MaterialId { get; set; }

    public decimal CantidadSolicitada { get; set; }

    public decimal CantidadRecibida { get; set; }

    public decimal CostoUnitarioUsd { get; set; }

    public decimal SubtotalUsd { get; set; }

    public OrdenCompra OrdenCompra { get; set; } = null!;

    public Material Material { get; set; } = null!;
}
