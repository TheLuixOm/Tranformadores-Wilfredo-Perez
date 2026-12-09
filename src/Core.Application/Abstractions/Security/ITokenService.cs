using Core.Domain.Entities;

namespace Core.Application.Abstractions.Security;

public sealed record TokenResult(string Token, DateTime ExpiraEn);

public sealed record RefreshTokenResult(string Token, string TokenHash, DateTime ExpiraEn);

public interface ITokenService
{
    TokenResult CrearToken(Usuario usuario);

    /// <summary>
    /// Genera un refresh token opaco y criptográficamente aleatorio (nunca se guarda en claro).
    /// </summary>
    RefreshTokenResult CrearRefreshToken();

    /// <summary>Calcula el hash SHA-256 con el que se persiste y busca un refresh token.</summary>
    string HashRefreshToken(string token);
}
