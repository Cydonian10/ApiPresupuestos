using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Domain.Enums;

namespace ApiPresupuestos.Application.UseCases.Todos.Commands.UpdateTodo;

public sealed record UpdateTodoCommand(Guid Id, string Title, string? Description, DateTimeOffset DueDate, TodoStatus Status) : IRequest<TodosDto?>;
