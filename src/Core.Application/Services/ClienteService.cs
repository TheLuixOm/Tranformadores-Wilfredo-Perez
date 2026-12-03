using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> ListAsync(CancellationToken ct = default);

    Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<ClienteDto> CreateAsync(CreateClienteRequest request, CancellationToken ct = default);

    Task<ClienteDto> UpdateAsync(Guid id, UpdateClienteRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class ClienteService : IClienteService
{
    public Task<IReadOnlyList<ClienteDto>> ListAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ClienteDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ClienteDto> CreateAsync(CreateClienteRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ClienteDto> UpdateAsync(Guid id, UpdateClienteRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task DeactivateAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();
}
