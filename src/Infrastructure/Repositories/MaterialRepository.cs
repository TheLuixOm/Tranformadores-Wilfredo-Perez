using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class MaterialRepository : Repository<Material>, IMaterialRepository
{
    public MaterialRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<bool> ExistsSkuAsync(
        string sku,
        Guid? excludeId = null,
        CancellationToken ct = default)
        => Set.AnyAsync(
            m => !m.IsDeleted
                 && m.Sku == sku
                 && (excludeId == null || m.Id != excludeId),
            ct);

    public Task<bool> TieneMovimientosAsync(Guid materialId, CancellationToken ct = default)
        => Context.MovimientosInventario.AnyAsync(m => m.MaterialId == materialId, ct);
}
