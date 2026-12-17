using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Commands.CreateProducto;

public sealed record CreateProductoCommand(string Nombre, string? Descripcion, decimal Precio) : IRequest<ProductoDto>;
