using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Application.Mappers.Todos;
using ApiPresupuestos.Application.Repositories.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Queries.ListTodos;

public sealed class ListTodosHandler(ITodoRepository repository)
    : IRequestHandler<ListTodosQuery, IReadOnlyList<TodosDto>>
{
    public async Task<IReadOnlyList<TodosDto>> HandleAsync(ListTodosQuery request, CancellationToken cancellationToken)
    {
        var todos = await repository.GetAllAsync(cancellationToken);
        return todos.Select(TodoMapper.ToDto).ToList();
    }
}
