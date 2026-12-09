using Core.Domain.Enums;

namespace Core.Application.Dtos;

public sealed record LoginRequest(string Correo, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record RevokeTokenRequest(string RefreshToken);

public sealed record LoginResponse(
    string Token,
    DateTime ExpiraEn,
    string RefreshToken,
    DateTime RefreshExpiraEn,
    Guid UsuarioId,
    string Nombre,
    string Correo,
    RolUsuario Rol);
