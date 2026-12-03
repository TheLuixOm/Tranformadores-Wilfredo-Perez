namespace Core.Domain.Exceptions;

public sealed class ConflictException : Exception
{
    public ConflictException(string mensaje)
        : base(mensaje)
    {
    }
}
