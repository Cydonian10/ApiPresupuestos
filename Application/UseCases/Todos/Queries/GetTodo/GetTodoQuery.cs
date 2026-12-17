using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Queries.GetTodo;

public sealed record GetTodoQuery(Guid Id) : IRequest<TodosDto?>;
