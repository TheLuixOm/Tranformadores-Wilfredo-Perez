namespace Core.Application.Dtos;

public sealed record CategoriaDto(Guid Id, string Nombre, bool IsDeleted);

public sealed record CreateCategoriaRequest(string Nombre);

public sealed record UpdateCategoriaRequest(string Nombre);
