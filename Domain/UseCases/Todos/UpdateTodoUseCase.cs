using ApiPresupuestos.Domain.Dtos.Todos;
using ApiPresupuestos.Domain.Mappers.Todos;
using ApiPresupuestos.Domain.Repositories.Todos;

namespace ApiPresupuestos.Domain.UseCases.Todos;

public class UpdateTodoUseCase(ITodoRepository repository)
{
    public async Task<TodosDto?> ExecuteAsync(Guid id, UpdateTodoDto dto, CancellationToken cancellationToken = default)
    {
        var todo = await repository.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return null;
        }

        TodoMapper.UpdateEntity(todo, dto);
        await repository.UpdateAsync(todo, cancellationToken);
        return TodoMapper.ToDto(todo);
    }
}
