using System.ComponentModel.DataAnnotations;
using ApiPresupuestos.Domain.Enums;

namespace ApiPresupuestos.Domain.Dtos.Todos;

public class UpdateTodoDto
{
    [Required]
    public required string Title { get; set; }

    public string? Description { get; set; }

    [Required]
    public required DateTimeOffset DueDate { get; set; }

    [Required]
    [EnumDataType(typeof(TodoStatus))]
    public required TodoStatus Status { get; set; }
}
