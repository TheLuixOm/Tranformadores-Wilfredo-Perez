using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

public sealed class CreateOrdenReparacionRequestValidator
    : AbstractValidator<CreateOrdenReparacionRequest>
{
    public CreateOrdenReparacionRequestValidator()
    {
        RuleFor(x => x.TransformadorId)
            .NotEmpty().WithMessage("El transformador es obligatorio.");

        RuleFor(x => x.ClienteId)
            .NotEmpty().WithMessage("El cliente es obligatorio.");

        RuleFor(x => x.TecnicoId)
            .NotEmpty().WithMessage("El técnico es obligatorio.");

        RuleFor(x => x.MotivoIngreso)
            .NotEmpty().WithMessage("El motivo de ingreso es obligatorio.")
            .MaximumLength(500).WithMessage("El motivo de ingreso no puede superar los 500 caracteres.");

        RuleFor(x => x.CostoEstimadoUsd)
            .GreaterThanOrEqualTo(0).WithMessage("El costo estimado no puede ser negativo.")
            .When(x => x.CostoEstimadoUsd.HasValue);
    }
}

public sealed class EstadoOrdenRequestValidator : AbstractValidator<EstadoOrdenRequest>
{
    public EstadoOrdenRequestValidator()
    {
        RuleFor(x => x.Estado)
            .IsInEnum().WithMessage("El estado de la orden no es válido.");
    }
}

public sealed class AnularOrdenRequestValidator : AbstractValidator<AnularOrdenRequest>
{
    public AnularOrdenRequestValidator()
    {
        RuleFor(x => x.Motivo)
            .NotEmpty().WithMessage("El motivo de anulación es obligatorio.")
            .MaximumLength(500).WithMessage("El motivo de anulación no puede superar los 500 caracteres.");
    }
}

public sealed class EntregarOrdenRequestValidator : AbstractValidator<EntregarOrdenRequest>
{
    public EntregarOrdenRequestValidator()
    {
        RuleFor(x => x.PersonaRetira)
            .NotEmpty().WithMessage("La persona que retira es obligatoria.")
            .MaximumLength(150).WithMessage("La persona que retira no puede superar los 150 caracteres.");

        RuleFor(x => x.DocumentoPersonaRetira)
            .NotEmpty().WithMessage("El documento de la persona que retira es obligatorio.")
            .MaximumLength(40).WithMessage("El documento no puede superar los 40 caracteres.");

        RuleFor(x => x.Observaciones)
            .MaximumLength(1000).WithMessage("Las observaciones no pueden superar los 1000 caracteres.");
    }
}

public sealed class ConsumirMaterialRequestValidator : AbstractValidator<ConsumirMaterialRequest>
{
    public ConsumirMaterialRequestValidator()
    {
        RuleFor(x => x.MaterialId)
            .NotEmpty().WithMessage("El material es obligatorio.");

        RuleFor(x => x.Cantidad)
            .GreaterThan(0).WithMessage("La cantidad consumida debe ser mayor que cero.");
    }
}
