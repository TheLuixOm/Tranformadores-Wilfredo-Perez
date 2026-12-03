using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IProveedorService
{
    Task<IReadOnlyList<ProveedorDto>> ListAsync(CancellationToken ct = default);

    Task<ProveedorDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<ProveedorDto> CreateAsync(CreateProveedorRequest request, CancellationToken ct = default);

    Task<ProveedorDto> UpdateAsync(Guid id, UpdateProveedorRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class ProveedorService : IProveedorService
{
    public Task<IReadOnlyList<ProveedorDto>> ListAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ProveedorDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ProveedorDto> CreateAsync(CreateProveedorRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<ProveedorDto> UpdateAsync(Guid id, UpdateProveedorRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task DeactivateAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();
}
