namespace ApiPresupuestos.Presentations.Dtos.Todos;

public class CreateTodoDto
{
    public required string Title { get; set; }

    public string? Description { get; set; }

    public required DateTimeOffset DueDate { get; set; }
}
