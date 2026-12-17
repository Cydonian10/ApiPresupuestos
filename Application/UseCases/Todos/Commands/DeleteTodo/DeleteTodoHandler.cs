using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Repositories.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Commands.DeleteTodo;

public sealed class DeleteTodoHandler(ITodoRepository repository)
    : IRequestHandler<DeleteTodoCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (todo is null)
        {
            return false;
        }

        await repository.DeleteAsync(todo, cancellationToken);
        return true;
    }
}
