using ApiPresupuestos.Domain.Dtos.Todos;
using ApiPresupuestos.Domain.Mappers.Todos;
using ApiPresupuestos.Domain.Repositories.Todos;

namespace ApiPresupuestos.Domain.UseCases.Todos;

public class CreateTodoUseCase(ITodoRepository repository)
{
    public async Task<TodosDto> ExecuteAsync(CreateTodoDto dto, CancellationToken cancellationToken = default)
    {
        var todo = TodoMapper.ToEntity(dto);
        await repository.CreateAsync(todo, cancellationToken);
        return TodoMapper.ToDto(todo);
    }
}
