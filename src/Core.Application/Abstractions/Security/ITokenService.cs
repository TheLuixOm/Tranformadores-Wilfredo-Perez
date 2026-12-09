using Core.Domain.Entities;

namespace Core.Application.Abstractions.Security;

public sealed record TokenResult(string Token, DateTime ExpiraEn);

public interface ITokenService
{
    TokenResult CrearToken(Usuario usuario);
}
