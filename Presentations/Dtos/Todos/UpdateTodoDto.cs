using ApiPresupuestos.Domain.Enums;

namespace ApiPresupuestos.Presentations.Dtos.Todos;

public class UpdateTodoDto
{
    public required string Title { get; set; }

    public string? Description { get; set; }

    public required DateTimeOffset DueDate { get; set; }

    public required TodoStatus Status { get; set; }
}
