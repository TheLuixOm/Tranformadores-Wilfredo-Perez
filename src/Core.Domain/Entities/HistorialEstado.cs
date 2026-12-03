using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class HistorialEstado : BaseEntity
{
    public Guid TransformadorId { get; set; }

    public Guid UsuarioId { get; set; }

    public DateTime FechaCambio { get; set; } = DateTime.UtcNow;

    public EstadoTransformador? EstadoAnterior { get; set; }

    public EstadoTransformador EstadoNuevo { get; set; }

    public Transformador Transformador { get; set; } = null!;

    public Usuario Usuario { get; set; } = null!;
}
