using Core.Application.Abstractions;
using Core.Application.Abstractions.Repositories;
using Core.Application.Abstractions.Security;
using Core.Application.Dtos;
using Core.Domain.Entities;
using Core.Domain.Exceptions;

namespace Core.Application.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

    Task<LoginResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken ct = default);

    Task RevokeAsync(RevokeTokenRequest request, CancellationToken ct = default);
}

public sealed class AuthService : IAuthService
{
    private const string MensajeCredenciales = "Correo o contraseña incorrectos.";
    private const string MensajeRefresh = "Refresh token inválido o expirado.";

    private readonly IUsuarioRepository _usuarios;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        IUsuarioRepository usuarios,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _usuarios = usuarios;
        _refreshTokens = refreshTokens;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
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

        var acceso = _tokenService.CrearToken(usuario);
        var refresco = _tokenService.CrearRefreshToken();

        await _refreshTokens.AddAsync(
            new RefreshToken
            {
                UsuarioId = usuario.Id,
                TokenHash = refresco.TokenHash,
                ExpiraEn = refresco.ExpiraEn
            },
            ct);

        await _unitOfWork.SaveChangesAsync(ct);

        return CrearRespuesta(usuario, acceso, refresco);
    }

    public async Task<LoginResponse> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new UnauthorizedException(MensajeRefresh);
        }

        var hash = _tokenService.HashRefreshToken(request.RefreshToken.Trim());
        var actual = await _refreshTokens.GetByHashAsync(hash, ct);

        if (actual is null || actual.RevocadoEn is not null || actual.ExpiraEn <= DateTime.UtcNow)
        {
            throw new UnauthorizedException(MensajeRefresh);
        }

        var usuario = await _usuarios.GetByIdAsync(actual.UsuarioId, ct);

        if (usuario is null || usuario.IsDeleted)
        {
            throw new UnauthorizedException(MensajeRefresh);
        }

        // Rotación: el token usado se revoca y se emite uno nuevo (uso único).
        var nuevo = _tokenService.CrearRefreshToken();

        actual.RevocadoEn = DateTime.UtcNow;
        actual.ReemplazadoPorHash = nuevo.TokenHash;
        _refreshTokens.Update(actual);

        await _refreshTokens.AddAsync(
            new RefreshToken
            {
                UsuarioId = usuario.Id,
                TokenHash = nuevo.TokenHash,
                ExpiraEn = nuevo.ExpiraEn
            },
            ct);

        var acceso = _tokenService.CrearToken(usuario);

        await _unitOfWork.SaveChangesAsync(ct);

        return CrearRespuesta(usuario, acceso, nuevo);
    }

    public async Task RevokeAsync(
        RevokeTokenRequest request,
        CancellationToken ct = default)
    {
        // Revocar es idempotente: un token ausente, inválido o ya revocado no es error.
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return;
        }

        var hash = _tokenService.HashRefreshToken(request.RefreshToken.Trim());
        var actual = await _refreshTokens.GetByHashAsync(hash, ct);

        if (actual is null || actual.RevocadoEn is not null)
        {
            return;
        }

        actual.RevocadoEn = DateTime.UtcNow;
        _refreshTokens.Update(actual);

        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static LoginResponse CrearRespuesta(
        Usuario usuario,
        TokenResult acceso,
        RefreshTokenResult refresco)
        => new(
            acceso.Token,
            acceso.ExpiraEn,
            refresco.Token,
            refresco.ExpiraEn,
            usuario.Id,
            usuario.Nombre,
            usuario.Correo,
            usuario.Rol);
}
