using Core.Domain.Common;

namespace Core.Domain.Entities;

/// <summary>
/// Refresh token opaco (nunca se guarda en claro). Se almacena únicamente su hash SHA-256
/// para poder validarlo, rotarlo y revocarlo sin exponer el valor original.
/// </summary>
public class RefreshToken : BaseEntity
{
    public Guid UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    /// <summary>Hash SHA-256 (hex, 64 caracteres) del token entregado al cliente.</summary>
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>Momento UTC en que el refresh token deja de ser válido.</summary>
    public DateTime ExpiraEn { get; set; }

    /// <summary>Momento UTC de revocación; <c>null</c> mientras siga vigente.</summary>
    public DateTime? RevocadoEn { get; set; }

    /// <summary>Hash del token que reemplazó a este durante una rotación.</summary>
    public string? ReemplazadoPorHash { get; set; }
}
