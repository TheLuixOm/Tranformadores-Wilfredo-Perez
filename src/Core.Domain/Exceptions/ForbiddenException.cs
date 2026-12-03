namespace Core.Domain.Exceptions;

public sealed class ForbiddenException : Exception
{
    public ForbiddenException(string mensaje)
        : base(mensaje)
    {
    }
}
