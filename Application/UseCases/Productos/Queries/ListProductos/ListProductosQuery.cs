using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Queries.ListProductos;

public sealed record ListProductosQuery : IRequest<IReadOnlyList<ProductoDto>>;
