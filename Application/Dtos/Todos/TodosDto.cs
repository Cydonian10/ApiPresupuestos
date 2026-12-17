using ApiPresupuestos.Domain.Enums;

namespace ApiPresupuestos.Application.Dtos.Todos;

public class TodosDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset DueDate { get; set; }
    public TodoStatus Status { get; set; }
    public bool Completed { get; set; }
}
