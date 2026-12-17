using ApiPresupuestos.Presentations.Dtos.Todos;
using FluentValidation;

namespace ApiPresupuestos.Presentations.Validations.Todos;

public class UpdateTodoValidator : AbstractValidator<UpdateTodoDto>
{
    public UpdateTodoValidator()
    {
        RuleFor(todo => todo.Title).NotEmpty().WithMessage("El título es obligatorio.");
        RuleFor(todo => todo.DueDate).NotEmpty().WithMessage("La fecha de vencimiento es obligatoria.");
        RuleFor(todo => todo.Status).IsInEnum().WithMessage("El estado no es válido.");
    }
}
