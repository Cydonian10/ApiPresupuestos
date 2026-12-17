using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Application.Mappers.Todos;
using ApiPresupuestos.Application.Repositories.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Queries.GetTodo;

public sealed class GetTodoHandler(ITodoRepository repository)
    : IRequestHandler<GetTodoQuery, TodosDto?>
{
    public async Task<TodosDto?> HandleAsync(GetTodoQuery request, CancellationToken cancellationToken)
    {
        var todo = await repository.GetByIdAsync(request.Id, cancellationToken);
        return todo is null ? null : TodoMapper.ToDto(todo);
    }
}
