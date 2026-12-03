using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class Transformador : BaseEntity
{
    public string NumeroSerie { get; set; } = string.Empty;

    public string Marca { get; set; } = string.Empty;

    public decimal PotenciaKva { get; set; }

    public int NumeroFases { get; set; }

    public string TensionPrimaria { get; set; } = string.Empty;

    public string TensionSecundaria { get; set; } = string.Empty;

    public EstadoTransformador Estado { get; set; } = EstadoTransformador.EnTaller;

    public bool Activo { get; set; } = true;
}
