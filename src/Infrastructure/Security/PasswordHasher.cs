using System.Security.Cryptography;
using Core.Application.Abstractions.Security;

namespace Infrastructure.Security;

/// <summary>
/// Compatible con el formato sembrado por Fase 2:
/// <c>PBKDF2-SHA256$iteraciones$saltBase64$hashBase64</c>.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    private const string Prefijo = "PBKDF2-SHA256";
    private const int IteracionesPorDefecto = 210_000;
    private const int TamanoSalt = 16;
    private const int TamanoHash = 32;

    public string Hash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        var salt = RandomNumberGenerator.GetBytes(TamanoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            IteracionesPorDefecto,
            HashAlgorithmName.SHA256,
            TamanoHash);

        return string.Join(
            '$',
            Prefijo,
            IteracionesPorDefecto,
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }

    public bool Verify(string password, string hash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(hash))
        {
            return false;
        }

        var partes = hash.Split('$');
        if (partes.Length != 4 || !string.Equals(partes[0], Prefijo, StringComparison.Ordinal))
        {
            return false;
        }

        if (!int.TryParse(partes[1], out var iteraciones) || iteraciones <= 0)
        {
            return false;
        }

        byte[] salt;
        byte[] esperado;
        try
        {
            salt = Convert.FromBase64String(partes[2]);
            esperado = Convert.FromBase64String(partes[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (salt.Length == 0 || esperado.Length == 0)
        {
            return false;
        }

        var calculado = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iteraciones,
            HashAlgorithmName.SHA256,
            esperado.Length);

        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
