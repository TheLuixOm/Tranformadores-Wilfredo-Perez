using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Abstractions.Security;
using Core.Application.Common;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Exceptions;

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
    private readonly ITransformadorRepository _transformadores;
    private readonly IHistorialEstadoRepository _historial;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public TransformadorService(
        ITransformadorRepository transformadores,
        IHistorialEstadoRepository historial,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork)
    {
        _transformadores = transformadores;
        _historial = historial;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TransformadorDto>> ListAsync(CancellationToken ct = default)
    {
        var transformadores = await _transformadores.ListAsync(ct);

        return transformadores
            .Where(t => !t.IsDeleted)
            .OrderBy(t => t.NumeroSerie)
            .Select(Map)
            .ToList();
    }

    public async Task<TransformadorDto> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Map(await ObtenerActivoAsync(id, ct));

    public async Task<TransformadorDto> CreateAsync(
        CreateTransformadorRequest request,
        CancellationToken ct = default)
    {
        var numeroSerie = NormalizarNumeroSerie(request.NumeroSerie);
        var marca = NormalizarMarca(request.Marca);
        var tensionPrimaria = NormalizarTension(request.TensionPrimaria, "TensionPrimaria");
        var tensionSecundaria = NormalizarTension(request.TensionSecundaria, "TensionSecundaria");

        ValidarDatos(request.PotenciaKva, request.NumeroFases);

        if (await _transformadores.ExistsNumeroSerieAsync(numeroSerie, null, ct))
        {
            throw new ConflictException($"Ya existe un transformador activo con el número de serie '{numeroSerie}'.");
        }

        var transformador = new Transformador
        {
            NumeroSerie = numeroSerie,
            Marca = marca,
            PotenciaKva = request.PotenciaKva,
            NumeroFases = request.NumeroFases,
            TensionPrimaria = tensionPrimaria,
            TensionSecundaria = tensionSecundaria,
            Estado = EstadoTransformador.EnTaller
        };

        await _transformadores.AddAsync(transformador, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Map(transformador);
    }

    public async Task<TransformadorDto> UpdateAsync(
        Guid id,
        UpdateTransformadorRequest request,
        CancellationToken ct = default)
    {
        var transformador = await ObtenerActivoAsync(id, ct);

        var numeroSerie = NormalizarNumeroSerie(request.NumeroSerie);
        var marca = NormalizarMarca(request.Marca);
        var tensionPrimaria = NormalizarTension(request.TensionPrimaria, "TensionPrimaria");
        var tensionSecundaria = NormalizarTension(request.TensionSecundaria, "TensionSecundaria");

        ValidarDatos(request.PotenciaKva, request.NumeroFases);

        if (await _transformadores.ExistsNumeroSerieAsync(numeroSerie, id, ct))
        {
            throw new ConflictException($"Ya existe otro transformador activo con el número de serie '{numeroSerie}'.");
        }

        // El estado solo cambia por CambiarEstadoAsync para conservar el historial.
        transformador.NumeroSerie = numeroSerie;
        transformador.Marca = marca;
        transformador.PotenciaKva = request.PotenciaKva;
        transformador.NumeroFases = request.NumeroFases;
        transformador.TensionPrimaria = tensionPrimaria;
        transformador.TensionSecundaria = tensionSecundaria;

        await _unitOfWork.SaveChangesAsync(ct);

        return Map(transformador);
    }

    public async Task<TransformadorDto> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoTransformadorRequest request,
        CancellationToken ct = default)
    {
        var transformador = await ObtenerActivoAsync(id, ct);
        var destino = request.Estado;

        Guard.Defined(destino, "Estado", "El estado del transformador no es válido.");

        if (transformador.Estado == EstadoTransformador.Baja)
        {
            throw new BusinessRuleException(
                "El transformador está dado de baja; ese estado es final y no admite cambios.");
        }

        if (destino == transformador.Estado)
        {
            throw new BusinessRuleException(
                $"El transformador ya se encuentra en el estado '{destino}'.");
        }

        var usuarioId = _currentUser.RequeridoId();
        var estadoAnterior = transformador.Estado;

        transformador.Estado = destino;

        var historial = new HistorialEstado
        {
            TransformadorId = transformador.Id,
            UsuarioId = usuarioId,
            FechaCambio = DateTime.UtcNow,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo = destino
        };

        await _historial.AddAsync(historial, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Map(transformador);
    }

    public async Task<IReadOnlyList<HistorialEstadoDto>> ListHistorialAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await ObtenerActivoAsync(id, ct);

        var historial = await _historial.ListByTransformadorAsync(id, ct);

        return historial
            .Select(h => new HistorialEstadoDto(
                h.Id,
                h.EstadoAnterior,
                h.EstadoNuevo,
                h.FechaCambio,
                h.Usuario?.Nombre ?? string.Empty))
            .ToList();
    }

    private async Task<Transformador> ObtenerActivoAsync(Guid id, CancellationToken ct)
    {
        var transformador = await _transformadores.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Transformador", id);

        if (transformador.IsDeleted)
        {
            throw new NotFoundException("Transformador", id);
        }

        return transformador;
    }

    private static string NormalizarNumeroSerie(string? numeroSerie)
    {
        Guard.Required(numeroSerie, "NumeroSerie", "El número de serie es obligatorio.");

        var normalizado = numeroSerie!.Trim();
        Guard.MaxLength(normalizado, 60, "NumeroSerie", "El número de serie no puede superar los 60 caracteres.");

        return normalizado;
    }

    private static string NormalizarMarca(string? marca)
    {
        Guard.Required(marca, "Marca", "La marca es obligatoria.");

        var normalizada = marca!.Trim();
        Guard.MaxLength(normalizada, 80, "Marca", "La marca no puede superar los 80 caracteres.");

        return normalizada;
    }

    private static string NormalizarTension(string? tension, string campo)
    {
        Guard.Required(tension, campo, "La tensión es obligatoria.");

        var normalizada = tension!.Trim();
        Guard.MaxLength(normalizada, 40, campo, "La tensión no puede superar los 40 caracteres.");

        return normalizada;
    }

    private static void ValidarDatos(decimal potenciaKva, int numeroFases)
    {
        Guard.Positive(potenciaKva, "PotenciaKva", "La potencia debe ser mayor que cero.");

        if (numeroFases <= 0)
        {
            throw new ValidationException("NumeroFases", "El número de fases debe ser mayor que cero.");
        }
    }

    private static TransformadorDto Map(Transformador transformador) => new(
        transformador.Id,
        transformador.NumeroSerie,
        transformador.Marca,
        transformador.PotenciaKva,
        transformador.NumeroFases,
        transformador.TensionPrimaria,
        transformador.TensionSecundaria,
        transformador.Estado,
        transformador.IsDeleted);
}
