using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class Notificacion : BaseEntity
{
    public Guid UsuarioId { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    public TipoNotificacion Tipo { get; set; }

    public string Mensaje { get; set; } = string.Empty;

    public bool Leida { get; set; }

    public Guid? MaterialId { get; set; }

    public Guid? OrdenReparacionId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public Material? Material { get; set; }

    public OrdenReparacion? OrdenReparacion { get; set; }
}
