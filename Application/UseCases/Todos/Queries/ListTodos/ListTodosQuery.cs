using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Queries.ListTodos;

public sealed record ListTodosQuery() : IRequest<IReadOnlyList<TodosDto>>;
