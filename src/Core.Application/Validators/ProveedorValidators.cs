using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

public sealed class CreateProveedorRequestValidator : AbstractValidator<CreateProveedorRequest>
{
    public CreateProveedorRequestValidator()
    {
        RuleFor(x => x.Rif)
            .NotEmpty().WithMessage("El RIF es obligatorio.")
            .MaximumLength(20).WithMessage("El RIF no puede superar los 20 caracteres.");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es obligatoria.")
            .MaximumLength(200).WithMessage("La razón social no puede superar los 200 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .MaximumLength(200).WithMessage("El correo no puede superar los 200 caracteres.")
            .EmailAddress().WithMessage("El correo no tiene un formato válido.");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es obligatoria.")
            .MaximumLength(300).WithMessage("La dirección no puede superar los 300 caracteres.");
    }
}

public sealed class UpdateProveedorRequestValidator : AbstractValidator<UpdateProveedorRequest>
{
    public UpdateProveedorRequestValidator()
    {
        RuleFor(x => x.Rif)
            .NotEmpty().WithMessage("El RIF es obligatorio.")
            .MaximumLength(20).WithMessage("El RIF no puede superar los 20 caracteres.");

        RuleFor(x => x.RazonSocial)
            .NotEmpty().WithMessage("La razón social es obligatoria.")
            .MaximumLength(200).WithMessage("La razón social no puede superar los 200 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.");

        RuleFor(x => x.Correo)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .MaximumLength(200).WithMessage("El correo no puede superar los 200 caracteres.")
            .EmailAddress().WithMessage("El correo no tiene un formato válido.");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es obligatoria.")
            .MaximumLength(300).WithMessage("La dirección no puede superar los 300 caracteres.");
    }
}
