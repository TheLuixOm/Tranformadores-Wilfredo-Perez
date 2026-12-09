using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

public sealed class CreateTransformadorRequestValidator : AbstractValidator<CreateTransformadorRequest>
{
    public CreateTransformadorRequestValidator()
    {
        RuleFor(x => x.NumeroSerie)
            .NotEmpty().WithMessage("El número de serie es obligatorio.")
            .MaximumLength(60).WithMessage("El número de serie no puede superar los 60 caracteres.");

        RuleFor(x => x.Marca)
            .NotEmpty().WithMessage("La marca es obligatoria.")
            .MaximumLength(80).WithMessage("La marca no puede superar los 80 caracteres.");

        RuleFor(x => x.PotenciaKva)
            .GreaterThan(0).WithMessage("La potencia debe ser mayor que cero.");

        RuleFor(x => x.NumeroFases)
            .Must(fases => fases is 1 or 3)
            .WithMessage("El número de fases debe ser 1 o 3.");

        RuleFor(x => x.TensionPrimaria)
            .NotEmpty().WithMessage("La tensión primaria es obligatoria.")
            .MaximumLength(40).WithMessage("La tensión primaria no puede superar los 40 caracteres.");

        RuleFor(x => x.TensionSecundaria)
            .NotEmpty().WithMessage("La tensión secundaria es obligatoria.")
            .MaximumLength(40).WithMessage("La tensión secundaria no puede superar los 40 caracteres.");
    }
}

public sealed class UpdateTransformadorRequestValidator : AbstractValidator<UpdateTransformadorRequest>
{
    public UpdateTransformadorRequestValidator()
    {
        RuleFor(x => x.NumeroSerie)
            .NotEmpty().WithMessage("El número de serie es obligatorio.")
            .MaximumLength(60).WithMessage("El número de serie no puede superar los 60 caracteres.");

        RuleFor(x => x.Marca)
            .NotEmpty().WithMessage("La marca es obligatoria.")
            .MaximumLength(80).WithMessage("La marca no puede superar los 80 caracteres.");

        RuleFor(x => x.PotenciaKva)
            .GreaterThan(0).WithMessage("La potencia debe ser mayor que cero.");

        RuleFor(x => x.NumeroFases)
            .Must(fases => fases is 1 or 3)
            .WithMessage("El número de fases debe ser 1 o 3.");

        RuleFor(x => x.TensionPrimaria)
            .NotEmpty().WithMessage("La tensión primaria es obligatoria.")
            .MaximumLength(40).WithMessage("La tensión primaria no puede superar los 40 caracteres.");

        RuleFor(x => x.TensionSecundaria)
            .NotEmpty().WithMessage("La tensión secundaria es obligatoria.")
            .MaximumLength(40).WithMessage("La tensión secundaria no puede superar los 40 caracteres.");
    }
}

public sealed class CambiarEstadoTransformadorRequestValidator
    : AbstractValidator<CambiarEstadoTransformadorRequest>
{
    public CambiarEstadoTransformadorRequestValidator()
    {
        RuleFor(x => x.Estado)
            .IsInEnum().WithMessage("El estado del transformador no es válido.");
    }
}
