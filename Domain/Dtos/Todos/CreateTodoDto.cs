using System.ComponentModel.DataAnnotations;

namespace ApiPresupuestos.Domain.Dtos.Todos;

public class CreateTodoDto
{
    [Required]
    public required string Title { get; set; }

    public string? Description { get; set; }

    [Required]
    public required DateTimeOffset DueDate { get; set; }
}
