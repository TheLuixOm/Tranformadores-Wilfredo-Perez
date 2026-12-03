using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Auditoría centralizada y append-only. Reemplaza las columnas
/// <c>CreatedAt/CreatedBy/UpdatedAt/UpdatedBy</c> del modelo anterior.
/// </summary>
public class RegistroAuditoria : BaseEntity
{
    public string Tabla { get; set; } = string.Empty;

    public Guid RegistroId { get; set; }

    public AccionAuditoria Accion { get; set; }

    public Guid? UsuarioId { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    /// <summary>Snapshot JSON anterior; se mapea a <c>jsonb</c> en Infrastructure.</summary>
    public string? ValoresAnteriores { get; set; }

    /// <summary>Snapshot JSON posterior; se mapea a <c>jsonb</c> en Infrastructure.</summary>
    public string? ValoresNuevos { get; set; }

    public string? Observacion { get; set; }

    public Usuario? Usuario { get; set; }
}
