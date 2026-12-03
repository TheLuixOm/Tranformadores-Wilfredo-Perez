using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class OrdenCompra : BaseEntity
{
    public string NumeroOrdenCompra { get; set; } = string.Empty;

    public Guid ProveedorId { get; set; }

    public Guid AdministradorId { get; set; }

    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;

    public DateTime? FechaRecepcion { get; set; }

    public EstadoOrdenCompra Estado { get; set; } = EstadoOrdenCompra.Pendiente;

    public decimal TotalUsd { get; set; }

    public Proveedor Proveedor { get; set; } = null!;

    public Usuario Administrador { get; set; } = null!;

    public ICollection<DetalleOrdenCompra> Detalles { get; set; } = new List<DetalleOrdenCompra>();
}
