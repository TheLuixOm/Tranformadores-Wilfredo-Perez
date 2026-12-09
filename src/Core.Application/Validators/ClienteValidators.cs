using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

public sealed class CreateClienteRequestValidator : AbstractValidator<CreateClienteRequest>
{
    public CreateClienteRequestValidator()
    {
        RuleFor(x => x.RifCedula)
            .NotEmpty().WithMessage("El RIF o cédula es obligatorio.")
            .MaximumLength(20).WithMessage("El RIF o cédula no puede superar los 20 caracteres.");

        RuleFor(x => x.NombreRazonSocial)
            .NotEmpty().WithMessage("El nombre o razón social es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre o razón social no puede superar los 200 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es obligatoria.")
            .MaximumLength(300).WithMessage("La dirección no puede superar los 300 caracteres.");

        RuleFor(x => x.Correo)
            .MaximumLength(200).WithMessage("El correo no puede superar los 200 caracteres.")
            .EmailAddress().WithMessage("El correo no tiene un formato válido.")
            .When(x => !string.IsNullOrWhiteSpace(x.Correo));
    }
}

public sealed class UpdateClienteRequestValidator : AbstractValidator<UpdateClienteRequest>
{
    public UpdateClienteRequestValidator()
    {
        RuleFor(x => x.NombreRazonSocial)
            .NotEmpty().WithMessage("El nombre o razón social es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre o razón social no puede superar los 200 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("La dirección es obligatoria.")
            .MaximumLength(300).WithMessage("La dirección no puede superar los 300 caracteres.");

        RuleFor(x => x.Correo)
            .MaximumLength(200).WithMessage("El correo no puede superar los 200 caracteres.")
            .EmailAddress().WithMessage("El correo no tiene un formato válido.")
            .When(x => !string.IsNullOrWhiteSpace(x.Correo));
    }
}
