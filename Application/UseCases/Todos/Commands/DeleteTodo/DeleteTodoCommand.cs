using ApiPresupuestos.Application.Common.Mediator;

namespace ApiPresupuestos.Application.UseCases.Todos.Commands.DeleteTodo;

public sealed record DeleteTodoCommand(Guid Id) : IRequest<bool>;
