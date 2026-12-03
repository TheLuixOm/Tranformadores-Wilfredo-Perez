using Core.Application.Dtos;

namespace Core.Application.Services;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> ListAsync(CancellationToken ct = default);

    Task<CategoriaDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<CategoriaDto> CreateAsync(CreateCategoriaRequest request, CancellationToken ct = default);

    Task<CategoriaDto> UpdateAsync(Guid id, UpdateCategoriaRequest request, CancellationToken ct = default);

    Task DeactivateAsync(Guid id, CancellationToken ct = default);
}

public sealed class CategoriaService : ICategoriaService
{
    public Task<IReadOnlyList<CategoriaDto>> ListAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<CategoriaDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<CategoriaDto> CreateAsync(CreateCategoriaRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<CategoriaDto> UpdateAsync(Guid id, UpdateCategoriaRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task DeactivateAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();
}
