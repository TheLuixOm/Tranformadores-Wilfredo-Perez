using Core.Domain.Exceptions;

namespace Core.Application.Common;

/// <summary>
/// Guard clauses de Fase 1–2. No sustituyen a FluentValidation (Fase 3):
/// solo convierten entradas inválidas en <see cref="ValidationException"/> (HTTP 400).
/// </summary>
internal static class Guard
{
    public static void Required(string? valor, string campo, string mensaje)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ValidationException(campo, mensaje);
        }
    }

    public static void MaxLength(string? valor, int maximo, string campo, string mensaje)
    {
        if (valor is not null && valor.Trim().Length > maximo)
        {
            throw new ValidationException(campo, mensaje);
        }
    }

    public static void NotEmpty(Guid valor, string campo, string mensaje)
    {
        if (valor == Guid.Empty)
        {
            throw new ValidationException(campo, mensaje);
        }
    }

    public static void Positive(decimal valor, string campo, string mensaje)
    {
        if (valor <= 0)
        {
            throw new ValidationException(campo, mensaje);
        }
    }

    public static void NotNegative(decimal valor, string campo, string mensaje)
    {
        if (valor < 0)
        {
            throw new ValidationException(campo, mensaje);
        }
    }

    public static void Defined<TEnum>(TEnum valor, string campo, string mensaje)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(valor))
        {
            throw new ValidationException(campo, mensaje);
        }
    }
}
