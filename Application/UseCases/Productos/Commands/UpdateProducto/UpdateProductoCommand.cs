using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Commands.UpdateProducto;

public sealed record UpdateProductoCommand(Guid Id, string Nombre, string? Descripcion, decimal Precio) : IRequest<ProductoDto?>;
