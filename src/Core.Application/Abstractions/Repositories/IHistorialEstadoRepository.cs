using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface IHistorialEstadoRepository : IRepository<HistorialEstado>
{
    Task<IReadOnlyList<HistorialEstado>> ListByTransformadorAsync(Guid transformadorId, CancellationToken ct = default);
}
