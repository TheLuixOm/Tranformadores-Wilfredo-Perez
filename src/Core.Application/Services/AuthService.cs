using Core.Application.Abstractions.Repositories;
using Core.Application.Abstractions.Security;
using Core.Application.Dtos;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
}

public sealed class AuthService : IAuthService
{
    private const string MensajeCredenciales = "Correo o contraseña incorrectos.";

    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUsuarioRepository usuarios,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _usuarios = usuarios;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Correo) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new UnauthorizedException(MensajeCredenciales);
        }

        var correo = request.Correo.Trim().ToLowerInvariant();
        var usuario = await _usuarios.GetByCorreoAsync(correo, ct);

        // Mismo mensaje para usuario inexistente y contraseña incorrecta: no se enumera.
        if (usuario is null || !_passwordHasher.Verify(request.Password, usuario.PasswordHash))
        {
            throw new UnauthorizedException(MensajeCredenciales);
        }

        var token = _tokenService.CrearToken(usuario);

        return new LoginResponse(
            token.Token,
            token.ExpiraEn,
            usuario.Id,
            usuario.Nombre,
            usuario.Correo,
            usuario.Rol);
    }
}
