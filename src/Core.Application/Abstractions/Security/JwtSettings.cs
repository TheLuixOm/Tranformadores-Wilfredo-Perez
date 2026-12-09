using System.ComponentModel.DataAnnotations;

namespace Core.Application.Abstractions.Security;

/// <summary>
/// Configuración de firma y validación del JWT. La sección se llama <c>Jwt</c>.
/// </summary>
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    [Required(ErrorMessage = "Jwt:Key es obligatorio.")]
    [MinLength(32, ErrorMessage = "Jwt:Key debe tener al menos 32 caracteres.")]
    public string Key { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Issuer es obligatorio.")]
    public string Issuer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jwt:Audience es obligatorio.")]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "Jwt:ExpirationMinutes debe estar entre 1 y 1440.")]
    public int ExpirationMinutes { get; set; } = 15;

    [Range(1, 365, ErrorMessage = "Jwt:RefreshTokenExpirationDays debe estar entre 1 y 365.")]
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
