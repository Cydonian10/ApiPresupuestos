using ApiPresupuestos.Domain.Dtos.Todos;
using ApiPresupuestos.Domain.Mappers.Todos;
using ApiPresupuestos.Domain.Repositories.Todos;

namespace ApiPresupuestos.Domain.UseCases.Todos;

public class ListTodosUseCase(ITodoRepository repository)
{
    public async Task<IReadOnlyList<TodosDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var todos = await repository.GetAllAsync(cancellationToken);
        return todos.Select(TodoMapper.ToDto).ToList();
    }
}
