using ApiPresupuestos.Domain.Enums;

namespace ApiPresupuestos.Domain.Entities;

public class Todo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset DueDate { get; set; }
    public TodoStatus Status { get; set; } = TodoStatus.NotStarted;
    public bool Completed => Status == TodoStatus.Completed;
}
