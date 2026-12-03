using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByCorreoAsync(string correo, CancellationToken ct = default);
}
