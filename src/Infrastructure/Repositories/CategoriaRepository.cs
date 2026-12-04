using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<bool> ExistsNombreAsync(
        string nombre,
        Guid? excludeId = null,
        CancellationToken ct = default)
        => Set.AnyAsync(
            c => !c.IsDeleted
                 && c.Nombre == nombre
                 && (excludeId == null || c.Id != excludeId),
            ct);
}
