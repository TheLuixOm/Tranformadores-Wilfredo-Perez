using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class HistorialEstadoRepository
    : Repository<HistorialEstado>, IHistorialEstadoRepository
{
    public HistorialEstadoRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<HistorialEstado>> ListByTransformadorAsync(
        Guid transformadorId,
        CancellationToken ct = default)
        => await Set.AsNoTracking()
            .Include(h => h.Usuario)
            .Where(h => h.TransformadorId == transformadorId)
            .OrderByDescending(h => h.FechaCambio)
            .ToListAsync(ct);
}
