namespace Core.Domain.Exceptions;

public sealed class ValidationException : Exception
{
    public ValidationException(string campo, string mensaje)
        : this(new Dictionary<string, string[]> { [campo] = [mensaje] })
    {
    }

    public ValidationException(IReadOnlyDictionary<string, string[]> errores)
        : base("Se produjeron errores de validación.")
    {
        Errors = errores;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
