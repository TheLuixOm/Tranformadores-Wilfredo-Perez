using Core.Application.Abstractions;
using Core.Domain.Exceptions;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Repositories;

/// <summary>
/// Único punto de guardado. EF Core ya envuelve <c>SaveChangesAsync</c> en una transacción,
/// así que los repositorios solo preparan los cambios y aquí se confirman todos juntos.
/// No hay reintentos automáticos: un conflicto se informa como <see cref="ConflictException"/>.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context) => _context = context;

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(
                "Conflicto de concurrencia: el registro fue modificado por otro usuario. Recargue los datos y reintente.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException postgres)
        {
            if (postgres.SqlState == "23505")
            {
                var detalle = string.IsNullOrWhiteSpace(postgres.ConstraintName)
                    ? string.Empty
                    : $" en '{postgres.ConstraintName}'";

                throw new ConflictException(
                    $"Conflicto de unicidad{detalle}: ya existe un registro con los mismos datos.");
            }

            if (postgres.SqlState == "23503")
            {
                throw new ConflictException(
                    "El registro está referenciado por otros datos y no puede modificarse.");
            }

            throw;
        }
    }
}
