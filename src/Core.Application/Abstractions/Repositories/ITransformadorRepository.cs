using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface ITransformadorRepository : IRepository<Transformador>
{
    Task<bool> ExistsNumeroSerieAsync(string numeroSerie, Guid? excludeId = null, CancellationToken ct = default);
}
