using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Queries.GetProducto;

public sealed record GetProductoQuery(Guid Id) : IRequest<ProductoDto?>;
