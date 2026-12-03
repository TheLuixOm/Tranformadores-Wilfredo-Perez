namespace Core.Domain.Exceptions;

public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string mensaje)
        : base(mensaje)
    {
    }
}
