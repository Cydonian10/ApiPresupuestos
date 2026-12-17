using ApiPresupuestos.Application.Dtos.Todos;
using FluentValidation;

namespace ApiPresupuestos.Presentations.Validations.Todos;

public class CreateTodoValidator : AbstractValidator<CreateTodoDto>
{
    public CreateTodoValidator()
    {
        RuleFor(todo => todo.Title).NotEmpty().WithMessage("El título es obligatorio.");
        RuleFor(todo => todo.DueDate).NotEmpty().WithMessage("La fecha de vencimiento es obligatoria.");
    }
}
