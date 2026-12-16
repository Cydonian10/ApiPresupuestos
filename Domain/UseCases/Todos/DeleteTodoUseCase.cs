using ApiPresupuestos.Domain.Repositories.Todos;

namespace ApiPresupuestos.Domain.UseCases.Todos;

public class DeleteTodoUseCase(ITodoRepository repository)
{
    public async Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var todo = await repository.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return false;
        }

        await repository.DeleteAsync(todo, cancellationToken);
        return true;
    }
}
