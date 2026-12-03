using Core.Domain.Common;

namespace Core.Domain.Entities;

public class Cliente : BaseEntity
{
    public string RifCedula { get; set; } = string.Empty;

    public string NombreRazonSocial { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public bool Activo { get; set; } = true;
}
