using Core.Domain.Enums;

namespace Core.Application.Dtos;

public sealed record TransformadorDto(
    Guid Id,
    string NumeroSerie,
    string Marca,
    decimal PotenciaKva,
    int NumeroFases,
    string TensionPrimaria,
    string TensionSecundaria,
    EstadoTransformador Estado,
    bool IsDeleted);

public sealed record CreateTransformadorRequest(
    string NumeroSerie,
    string Marca,
    decimal PotenciaKva,
    int NumeroFases,
    string TensionPrimaria,
    string TensionSecundaria);

public sealed record UpdateTransformadorRequest(
    string NumeroSerie,
    string Marca,
    decimal PotenciaKva,
    int NumeroFases,
    string TensionPrimaria,
    string TensionSecundaria);

public sealed record CambiarEstadoTransformadorRequest(EstadoTransformador Estado);

public sealed record HistorialEstadoDto(
    Guid Id,
    EstadoTransformador? EstadoAnterior,
    EstadoTransformador EstadoNuevo,
    DateTime FechaCambio,
    string NombreUsuario);
