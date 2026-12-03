using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface IConsumoMaterialRepository : IRepository<ConsumoMaterial>
{
    Task<IReadOnlyList<ConsumoMaterial>> ListByOrdenAsync(Guid ordenReparacionId, CancellationToken ct = default);
}
