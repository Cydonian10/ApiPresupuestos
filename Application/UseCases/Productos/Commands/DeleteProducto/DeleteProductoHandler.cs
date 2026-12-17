using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Repositories.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Commands.DeleteProducto;

public sealed class DeleteProductoHandler(IProductoRepository repository)
    : IRequestHandler<DeleteProductoCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (producto is null)
        {
            return false;
        }

        await repository.DeleteAsync(producto, cancellationToken);
        return true;
    }
}
