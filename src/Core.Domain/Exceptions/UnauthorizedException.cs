namespace Core.Domain.Exceptions;

/// <summary>Credenciales inválidas o ausencia de identidad: se traduce a 401.</summary>
public sealed class UnauthorizedException : Exception
{
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}
