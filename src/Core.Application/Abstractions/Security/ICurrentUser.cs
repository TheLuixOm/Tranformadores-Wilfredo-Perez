using Core.Domain.Enums;

namespace Core.Application.Abstractions.Security;

/// <summary>
/// Identidad del usuario autenticado en la petición actual.
/// La implementación vive en la capa de presentación (HttpContext).
/// </summary>
public interface ICurrentUser
{
    Guid? UsuarioId { get; }

    string? Correo { get; }

    string? Nombre { get; }

    RolUsuario? Rol { get; }

    bool EstaAutenticado { get; }

    /// <summary>Devuelve el id o lanza <c>UnauthorizedException</c> si no hay usuario.</summary>
    Guid RequeridoId();
}
