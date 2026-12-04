namespace Core.Domain.Common;

/// <summary>
/// Identidad y auditoría común de todas las entidades.
/// <para>
/// El borrado es lógico: <see cref="IsDeleted"/> oculta el registro mediante el filtro global
/// de EF Core y nunca se elimina físicamente. Las fechas de auditoría se marcan en UTC desde
/// <c>AppDbContext.SaveChangesAsync</c>; no dependen de valores por defecto de la base de datos.
/// </para>
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    /// <summary>Momento UTC en que se insertó el registro.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Momento UTC de la última modificación del registro.</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Indica que el registro fue borrado lógicamente.</summary>
    public bool IsDeleted { get; set; }
}
