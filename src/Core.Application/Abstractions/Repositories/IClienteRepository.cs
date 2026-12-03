using Core.Domain.Entities;

namespace Core.Application.Abstractions.Repositories;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<bool> ExistsRifCedulaAsync(string rifCedula, Guid? excludeId = null, CancellationToken ct = default);

    Task<bool> TieneOrdenesReparacionAsync(Guid clienteId, CancellationToken ct = default);
}
