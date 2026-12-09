using Core.Application.Dtos;
using Core.Domain.Enums;
using FluentValidation;

namespace Core.Application.Validators;

public sealed class RegistrarEntradaRequestValidator : AbstractValidator<RegistrarEntradaRequest>
{
    public RegistrarEntradaRequestValidator()
    {
        RuleFor(x => x.MaterialId)
            .NotEmpty().WithMessage("El material es obligatorio.");

        RuleFor(x => x.Cantidad)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.");

        RuleFor(x => x.CostoUnitarioUsd)
            .GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");

        RuleFor(x => x.Referencia)
            .MaximumLength(200).WithMessage("La referencia no puede superar los 200 caracteres.");
    }
}

public sealed class RegistrarMovimientoRequestValidator
    : AbstractValidator<RegistrarMovimientoRequest>
{
    public RegistrarMovimientoRequestValidator()
    {
        RuleFor(x => x.MaterialId)
            .NotEmpty().WithMessage("El material es obligatorio.");

        RuleFor(x => x.Cantidad)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.");

        RuleFor(x => x.Referencia)
            .MaximumLength(200).WithMessage("La referencia no puede superar los 200 caracteres.");
    }
}

public sealed class RegistrarAjusteRequestValidator : AbstractValidator<RegistrarAjusteRequest>
{
    public RegistrarAjusteRequestValidator()
    {
        RuleFor(x => x.MaterialId)
            .NotEmpty().WithMessage("El material es obligatorio.");

        RuleFor(x => x.Cantidad)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.");

        RuleFor(x => x.Tipo)
            .Must(tipo => tipo is TipoMovimiento.AjustePositivo or TipoMovimiento.AjusteNegativo)
            .WithMessage("El tipo de ajuste debe ser 'AjustePositivo' o 'AjusteNegativo'.");

        RuleFor(x => x.Referencia)
            .MaximumLength(200).WithMessage("La referencia no puede superar los 200 caracteres.");
    }
}

public sealed class RegistrarConsumoRequestValidator : AbstractValidator<RegistrarConsumoRequest>
{
    public RegistrarConsumoRequestValidator()
    {
        RuleFor(x => x.OrdenId)
            .NotEmpty().WithMessage("La orden de reparación es obligatoria.");

        RuleFor(x => x.MaterialId)
            .NotEmpty().WithMessage("El material es obligatorio.");

        RuleFor(x => x.Cantidad)
            .GreaterThan(0).WithMessage("La cantidad consumida debe ser mayor que cero.");
    }
}
