using ApiPresupuestos.Application.Common.Mediator;

namespace ApiPresupuestos.Application.UseCases.Productos.Commands.DeleteProducto;

public sealed record DeleteProductoCommand(Guid Id) : IRequest<bool>;
