using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface IProveedorRepository : IRepository<Proveedor>
{
    Task<bool> ExistsRifAsync(string rif, Guid? excludeId = null, CancellationToken ct = default);

    Task<bool> TieneOrdenesCompraAsync(Guid proveedorId, CancellationToken ct = default);
}
