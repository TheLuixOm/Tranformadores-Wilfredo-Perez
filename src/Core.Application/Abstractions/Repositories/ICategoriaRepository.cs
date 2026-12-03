using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<bool> ExistsNombreAsync(string nombre, Guid? excludeId = null, CancellationToken ct = default);
}
