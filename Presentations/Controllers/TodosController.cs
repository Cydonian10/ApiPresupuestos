using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Presentations.Dtos.Todos;
using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.UseCases.Todos.Commands.CreateTodo;
using ApiPresupuestos.Application.UseCases.Todos.Commands.UpdateTodo;
using ApiPresupuestos.Application.UseCases.Todos.Commands.DeleteTodo;
using ApiPresupuestos.Application.UseCases.Todos.Queries.GetTodo;
using ApiPresupuestos.Application.UseCases.Todos.Queries.ListTodos;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace ApiPresupuestos.Presentations.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController(
    IMediator mediator,
    IValidator<CreateTodoDto> createValidator,
    IValidator<UpdateTodoDto> updateValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TodosDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await mediator.SendAsync(new ListTodosQuery(), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TodosDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var todo = await mediator.SendAsync(new GetTodoQuery(id), cancellationToken);
        return todo is null ? NotFound() : Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult<TodosDto>> Create(CreateTodoDto dto, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid) return ValidationError(validation);

        var todo = await mediator.SendAsync(new CreateTodoCommand(dto.Title, dto.Description, dto.DueDate), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodosDto>> Update(Guid id, UpdateTodoDto dto, CancellationToken cancellationToken)
    {
        var validation = await updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid) return ValidationError(validation);

        var todo = await mediator.SendAsync(new UpdateTodoCommand(id, dto.Title, dto.Description, dto.DueDate, dto.Status), cancellationToken);
        return todo is null ? NotFound() : Ok(todo);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await mediator.SendAsync(new DeleteTodoCommand(id), cancellationToken) ? NoContent() : NotFound();

    private ActionResult ValidationError(ValidationResult validation)
    {
        foreach (var error in validation.Errors)
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

        return ValidationProblem(ModelState);
    }
}
