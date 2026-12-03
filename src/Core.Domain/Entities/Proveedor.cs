using Core.Domain.Common;

namespace Core.Domain.Entities;

public class Proveedor : BaseEntity
{
    public string Rif { get; set; } = string.Empty;

    public string RazonSocial { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}
