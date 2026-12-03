using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface IOrdenReparacionRepository : IRepository<OrdenReparacion>
{
    Task<bool> TieneOrdenActivaAsync(Guid transformadorId, CancellationToken ct = default);

    Task<OrdenReparacion?> GetByIdConConsumosAsync(Guid id, CancellationToken ct = default);
}
