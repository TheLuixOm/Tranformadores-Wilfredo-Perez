using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class MovimientoInventario : BaseEntity
{
    public string NumeroDocumento { get; set; } = string.Empty;

    public Guid MaterialId { get; set; }

    public Guid UsuarioId { get; set; }

    public TipoMovimiento Tipo { get; set; }

    public MotivoMovimiento Motivo { get; set; }

    public decimal Cantidad { get; set; }

    public decimal CostoUnitarioUsd { get; set; }

    public decimal SaldoResultante { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    public string? Referencia { get; set; }

    public Guid? OrdenCompraId { get; set; }

    public Guid? OrdenReparacionId { get; set; }

    public Material Material { get; set; } = null!;

    public Usuario Usuario { get; set; } = null!;

    public OrdenCompra? OrdenCompra { get; set; }

    public OrdenReparacion? OrdenReparacion { get; set; }
}
