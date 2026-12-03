using Core.Application.Dtos;

namespace Core.Application.Services;

public interface ITransformadorService
{
    Task<IReadOnlyList<TransformadorDto>> ListAsync(CancellationToken ct = default);

    Task<TransformadorDto> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<TransformadorDto> CreateAsync(CreateTransformadorRequest request, CancellationToken ct = default);

    Task<TransformadorDto> UpdateAsync(Guid id, UpdateTransformadorRequest request, CancellationToken ct = default);

    Task<TransformadorDto> CambiarEstadoAsync(Guid id, CambiarEstadoTransformadorRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<HistorialEstadoDto>> ListHistorialAsync(Guid id, CancellationToken ct = default);
}

public sealed class TransformadorService : ITransformadorService
{
    public Task<IReadOnlyList<TransformadorDto>> ListAsync(CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<TransformadorDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<TransformadorDto> CreateAsync(CreateTransformadorRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<TransformadorDto> UpdateAsync(Guid id, UpdateTransformadorRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<TransformadorDto> CambiarEstadoAsync(Guid id, CambiarEstadoTransformadorRequest request, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<HistorialEstadoDto>> ListHistorialAsync(Guid id, CancellationToken ct = default)
        => throw new NotImplementedException();
}
