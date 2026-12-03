using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class ConsumoMaterialRepository
    : Repository<ConsumoMaterial>, IConsumoMaterialRepository
{
    public ConsumoMaterialRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<ConsumoMaterial>> ListByOrdenAsync(
        Guid ordenReparacionId,
        CancellationToken ct = default)
        => await Set.AsNoTracking()
            .Include(c => c.Material)
            .Where(c => c.OrdenReparacionId == ordenReparacionId)
            .OrderBy(c => c.Material.Nombre)
            .ThenBy(c => c.Id)
            .ToListAsync(ct);
}
