using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<Usuario?> GetByCorreoAsync(string correo, CancellationToken ct = default)
        => Set.FirstOrDefaultAsync(u => u.Correo == correo && !u.IsDeleted, ct);
}
