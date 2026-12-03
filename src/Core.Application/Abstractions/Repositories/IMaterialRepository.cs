using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface IMaterialRepository : IRepository<Material>
{
    Task<bool> ExistsSkuAsync(string sku, Guid? excludeId = null, CancellationToken ct = default);

    Task<bool> TieneMovimientosAsync(Guid materialId, CancellationToken ct = default);
}
