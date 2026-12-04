using Core.Application.Abstractions.Repositories;
using Core.Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class ProveedorRepository : Repository<Proveedor>, IProveedorRepository
{
    public ProveedorRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<bool> ExistsRifAsync(
        string rif,
        Guid? excludeId = null,
        CancellationToken ct = default)
        => Set.AnyAsync(
            p => !p.IsDeleted
                 && p.Rif == rif
                 && (excludeId == null || p.Id != excludeId),
            ct);

    public Task<bool> TieneOrdenesCompraAsync(Guid proveedorId, CancellationToken ct = default)
        => Context.OrdenesCompra.AnyAsync(o => o.ProveedorId == proveedorId, ct);
}
