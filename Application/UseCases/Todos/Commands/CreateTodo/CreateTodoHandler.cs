using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Application.Mappers.Todos;
using ApiPresupuestos.Domain.Repositories.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Commands.CreateTodo;

public sealed class CreateTodoHandler(ITodoRepository repository)
    : IRequestHandler<CreateTodoCommand, TodosDto>
{
    public async Task<TodosDto> HandleAsync(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = TodoMapper.ToEntity(request.Dto);
        await repository.CreateAsync(todo, cancellationToken);
        return TodoMapper.ToDto(todo);
    }
}
