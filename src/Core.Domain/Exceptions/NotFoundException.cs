namespace Core.Domain.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(string mensaje)
        : base(mensaje)
    {
    }

    public NotFoundException(string entidad, object clave)
        : base($"{entidad} con clave '{clave}' no fue encontrado.")
    {
    }
}
