using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Application.UseCases.Todos.Commands.CreateTodo;
using ApiPresupuestos.Application.UseCases.Todos.Commands.UpdateTodo;
using ApiPresupuestos.Domain.Entities;

namespace ApiPresupuestos.Application.Mappers.Todos;

public static class TodoMapper
{
    public static Todo ToEntity(CreateTodoCommand command)
    {
        return new Todo
        {
            Title = command.Title,
            Description = command.Description,
            DueDate = command.DueDate.ToUniversalTime()
        };
    }

    public static TodosDto ToDto(Todo todo)
    {
        return new TodosDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            DueDate = todo.DueDate,
            Status = todo.Status,
            Completed = todo.Completed
        };
    }

    public static void UpdateEntity(Todo todo, UpdateTodoCommand command)
    {
        todo.Title = command.Title;
        todo.Description = command.Description;
        todo.DueDate = command.DueDate.ToUniversalTime();
        todo.Status = command.Status;
    }
}
