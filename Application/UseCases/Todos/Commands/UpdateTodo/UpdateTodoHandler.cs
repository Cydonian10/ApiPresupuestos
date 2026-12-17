using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Application.Mappers.Todos;
using ApiPresupuestos.Domain.Repositories.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Commands.UpdateTodo;

public sealed class UpdateTodoHandler(ITodoRepository repository)
    : IRequestHandler<UpdateTodoCommand, TodosDto?>
{
    public async Task<TodosDto?> HandleAsync(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (todo is null)
        {
            return null;
        }

        TodoMapper.UpdateEntity(todo, request.Dto);
        await repository.UpdateAsync(todo, cancellationToken);
        return TodoMapper.ToDto(todo);
    }
}
