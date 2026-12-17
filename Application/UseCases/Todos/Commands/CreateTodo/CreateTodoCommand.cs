using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Commands.CreateTodo;

public sealed record CreateTodoCommand(string Title, string? Description, DateTimeOffset DueDate) : IRequest<TodosDto>;
