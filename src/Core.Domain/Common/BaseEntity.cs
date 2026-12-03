namespace Core.Domain.Common;

/// <summary>
/// Identidad común de todas las entidades. La auditoría vive en
/// <c>RegistrosAuditoria</c> y la desactivación se representa con
/// <c>Activo</c>/<c>Activa</c>; no hay columnas de auditoría ni soft delete.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
}
