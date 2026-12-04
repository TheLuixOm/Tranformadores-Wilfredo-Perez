using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class TransformadorRepository
    : Repository<Transformador>, ITransformadorRepository
{
    public TransformadorRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<bool> ExistsNumeroSerieAsync(
        string numeroSerie,
        Guid? excludeId = null,
        CancellationToken ct = default)
        => Set.AnyAsync(
            t => !t.IsDeleted
                 && t.NumeroSerie == numeroSerie
                 && (excludeId == null || t.Id != excludeId),
            ct);
}
