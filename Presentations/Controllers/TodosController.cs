using ApiPresupuestos.Domain.Dtos.Todos;
using ApiPresupuestos.Domain.UseCases.Todos;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace ApiPresupuestos.Presentations.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController(
    ListTodosUseCase listTodos,
    GetTodoUseCase getTodo,
    CreateTodoUseCase createTodo,
    UpdateTodoUseCase updateTodo,
    DeleteTodoUseCase deleteTodo,
    IValidator<CreateTodoDto> createValidator,
    IValidator<UpdateTodoDto> updateValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodosDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await listTodos.ExecuteAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TodosDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var todo = await getTodo.ExecuteAsync(id, cancellationToken);
        return todo is null ? NotFound() : Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult<TodosDto>> Create(CreateTodoDto dto, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid) return ValidationError(validation);

        var todo = await createTodo.ExecuteAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodosDto>> Update(Guid id, UpdateTodoDto dto, CancellationToken cancellationToken)
    {
        var validation = await updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid) return ValidationError(validation);

        var todo = await updateTodo.ExecuteAsync(id, dto, cancellationToken);
        return todo is null ? NotFound() : Ok(todo);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await deleteTodo.ExecuteAsync(id, cancellationToken) ? NoContent() : NotFound();

    private ActionResult ValidationError(ValidationResult validation)
    {
        foreach (var error in validation.Errors)
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

        return ValidationProblem(ModelState);
    }
}
