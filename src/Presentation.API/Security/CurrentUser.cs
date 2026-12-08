using System.Security.Claims;
using Core.Application.Abstractions.Security;
using Core.Domain.Enums;
using Core.Domain.Exceptions;

namespace Presentation.API.Security;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool EstaAutenticado => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UsuarioId
        => Guid.TryParse(Principal?.FindFirst("sub")?.Value, out var id) ? id : null;

    public string? Correo => Principal?.FindFirst("email")?.Value;

    public string? Nombre => Principal?.FindFirst("name")?.Value;

    public RolUsuario? Rol
        => Enum.TryParse<RolUsuario>(Principal?.FindFirst("role")?.Value, ignoreCase: true, out var rol)
            ? rol
            : null;

    public Guid RequeridoId()
        => UsuarioId ?? throw new UnauthorizedException("No hay un usuario autenticado en la petición.");
}
