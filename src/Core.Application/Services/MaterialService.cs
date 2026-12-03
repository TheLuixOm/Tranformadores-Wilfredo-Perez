using Core.Application.Dtos;

namespace Core.Application.Services;

public interface IMaterialService
{
    Task<IReadOnlyList<MaterialDto>> ListAsync(CancellationToken ct = default);

    Task<MaterialDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<MaterialDto> CreateAsync(CreateMaterialRequest request, CancellationToken ct = default);

    Task<MaterialDto> UpdateAsync(Guid id, UpdateMaterialRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class MaterialService : IMaterialService
{
    public Task<IReadOnlyList<MaterialDto>> ListAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<MaterialDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<MaterialDto> CreateAsync(CreateMaterialRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<MaterialDto> UpdateAsync(Guid id, UpdateMaterialRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task DeactivateAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();
}
