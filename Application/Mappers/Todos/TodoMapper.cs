using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Domain.Entities;

namespace ApiPresupuestos.Application.Mappers.Todos;

public static class TodoMapper
{
    public static Todo ToEntity(CreateTodoDto dto)
    {
        return new Todo
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate.ToUniversalTime()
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

    public static void UpdateEntity(Todo todo, UpdateTodoDto dto)
    {
        todo.Title = dto.Title;
        todo.Description = dto.Description;
        todo.DueDate = dto.DueDate.ToUniversalTime();
        todo.Status = dto.Status;
    }
}
