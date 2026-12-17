using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Commands.UpdateTodo;

public sealed record UpdateTodoCommand(Guid Id, UpdateTodoDto Dto) : IRequest<TodosDto?>;
