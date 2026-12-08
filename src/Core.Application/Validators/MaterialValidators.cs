using Core.Application.Dtos;
using FluentValidation;

namespace Core.Application.Validators;

public sealed class CreateMaterialRequestValidator : AbstractValidator<CreateMaterialRequest>
{
    public CreateMaterialRequestValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("El SKU es obligatorio.")
            .MaximumLength(40).WithMessage("El SKU no puede superar los 40 caracteres.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del material es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

        RuleFor(x => x.CategoriaId)
            .NotEmpty().WithMessage("La categoría es obligatoria.");

        RuleFor(x => x.UnidadMedida)
            .IsInEnum().WithMessage("La unidad de medida no es válida.");

        RuleFor(x => x.CostoUnitarioUsd)
            .GreaterThan(0).WithMessage("El costo unitario debe ser mayor que cero.");

        RuleFor(x => x.StockMinimo)
            .GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");

        RuleFor(x => x.NivelPrecaucion)
            .GreaterThanOrEqualTo(0).WithMessage("El nivel de precaución no puede ser negativo.")
            .Must((request, nivel) => !nivel.HasValue || nivel.Value < request.StockMinimo)
            .WithMessage("El nivel de precaución debe ser menor que el stock mínimo.")
            .When(x => x.NivelPrecaucion.HasValue);

        RuleFor(x => x.StockMaximo)
            .Must((request, stockMaximo) => !stockMaximo.HasValue || stockMaximo.Value > request.StockMinimo)
            .WithMessage("El stock máximo debe ser mayor que el stock mínimo.")
            .When(x => x.StockMaximo.HasValue);
    }
}

public sealed class UpdateMaterialRequestValidator : AbstractValidator<UpdateMaterialRequest>
{
    public UpdateMaterialRequestValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("El SKU es obligatorio.")
            .MaximumLength(40).WithMessage("El SKU no puede superar los 40 caracteres.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del material es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

        RuleFor(x => x.CategoriaId)
            .NotEmpty().WithMessage("La categoría es obligatoria.");

        RuleFor(x => x.UnidadMedida)
            .IsInEnum().WithMessage("La unidad de medida no es válida.");

        RuleFor(x => x.CostoUnitarioUsd)
            .GreaterThan(0).WithMessage("El costo unitario debe ser mayor que cero.");

        RuleFor(x => x.StockMinimo)
            .GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");

        RuleFor(x => x.NivelPrecaucion)
            .GreaterThanOrEqualTo(0).WithMessage("El nivel de precaución no puede ser negativo.")
            .Must((request, nivel) => !nivel.HasValue || nivel.Value < request.StockMinimo)
            .WithMessage("El nivel de precaución debe ser menor que el stock mínimo.")
            .When(x => x.NivelPrecaucion.HasValue);

        RuleFor(x => x.StockMaximo)
            .Must((request, stockMaximo) => !stockMaximo.HasValue || stockMaximo.Value > request.StockMinimo)
            .WithMessage("El stock máximo debe ser mayor que el stock mínimo.")
            .When(x => x.StockMaximo.HasValue);
    }
}
