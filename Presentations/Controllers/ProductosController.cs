using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;
using ApiPresupuestos.Presentations.Dtos.Productos;
using ApiPresupuestos.Application.UseCases.Productos.Commands.CreateProducto;
using ApiPresupuestos.Application.UseCases.Productos.Commands.UpdateProducto;
using ApiPresupuestos.Application.UseCases.Productos.Commands.DeleteProducto;
using ApiPresupuestos.Application.UseCases.Productos.Queries.GetProducto;
using ApiPresupuestos.Application.UseCases.Productos.Queries.ListProductos;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace ApiPresupuestos.Presentations.Controllers;

[ApiController]
[Route("api/productos")]
public sealed class ProductosController(
    IMediator mediator,
    IValidator<CreateProductoDto> createValidator,
    IValidator<UpdateProductoDto> updateValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await mediator.SendAsync(new ListProductosQuery(), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductoDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var producto = await mediator.SendAsync(new GetProductoQuery(id), cancellationToken);
        return producto is null ? NotFound() : Ok(producto);
    }

    [HttpPost]
    public async Task<ActionResult<ProductoDto>> Create(CreateProductoDto dto, CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationError(validation);
        }

        var producto = await mediator.SendAsync(
            new CreateProductoCommand(dto.Nombre, dto.Descripcion, dto.Precio), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductoDto>> Update(
        Guid id, UpdateProductoDto dto, CancellationToken cancellationToken)
    {
        var validation = await updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
        {
            return ValidationError(validation);
        }

        var producto = await mediator.SendAsync(
            new UpdateProductoCommand(id, dto.Nombre, dto.Descripcion, dto.Precio), cancellationToken);
        return producto is null ? NotFound() : Ok(producto);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await mediator.SendAsync(new DeleteProductoCommand(id), cancellationToken) ? NoContent() : NotFound();

    private ActionResult ValidationError(ValidationResult validation)
    {
        foreach (var error in validation.Errors)
        {
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        return ValidationProblem(ModelState);
    }
}
