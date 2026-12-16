using ApiPresupuestos.Domain.Dtos.Todos;
using ApiPresupuestos.Domain.Mappers.Todos;
using ApiPresupuestos.Domain.Repositories.Todos;

namespace ApiPresupuestos.Domain.UseCases.Todos;

public class GetTodoUseCase(ITodoRepository repository)
{
    public async Task<TodosDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var todo = await repository.GetByIdAsync(id, cancellationToken);
        return todo is null ? null : TodoMapper.ToDto(todo);
    }
}
