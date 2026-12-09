using Core.Domain.Enums;

namespace Core.Application.Dtos;

public sealed record LoginRequest(string Correo, string Password);

public sealed record LoginResponse(
    string Token,
    DateTime ExpiraEn,
    Guid UsuarioId,
    string Nombre,
    string Correo,
    RolUsuario Rol);
