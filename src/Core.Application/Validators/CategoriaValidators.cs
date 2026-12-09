using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

public sealed class CreateCategoriaRequestValidator : AbstractValidator<CreateCategoriaRequest>
{
    public CreateCategoriaRequestValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");
    }
}

public sealed class UpdateCategoriaRequestValidator : AbstractValidator<UpdateCategoriaRequest>
{
    public UpdateCategoriaRequestValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");
    }
}
