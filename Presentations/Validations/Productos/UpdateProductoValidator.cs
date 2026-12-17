using ApiPresupuestos.Presentations.Dtos.Productos;
using FluentValidation;

namespace ApiPresupuestos.Presentations.Validations.Productos;

public sealed class UpdateProductoValidator : AbstractValidator<UpdateProductoDto>
{
    public UpdateProductoValidator()
    {
        RuleFor(producto => producto.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre admite hasta 150 caracteres.");

        RuleFor(producto => producto.Descripcion)
            .MaximumLength(500).WithMessage("La descripción admite hasta 500 caracteres.");

        RuleFor(producto => producto.Precio)
            .GreaterThanOrEqualTo(0m).WithMessage("El precio no puede ser negativo.")
            .PrecisionScale(18, 2, ignoreTrailingZeros: true)
            .WithMessage("El precio admite hasta 16 dígitos enteros y 2 decimales.");
    }
}
