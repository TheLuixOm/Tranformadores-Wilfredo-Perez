namespace Core.Application.Abstractions.Security;

/// <summary>
/// Verifica y genera hashes PBKDF2-SHA256 en el formato
/// <c>PBKDF2-SHA256$iteraciones$saltBase64$hashBase64</c>.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string hash);
}
