using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;
using ApiPresupuestos.Application.Mappers.Productos;
using ApiPresupuestos.Application.Repositories.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Commands.UpdateProducto;

public sealed class UpdateProductoHandler(IProductoRepository repository)
    : IRequestHandler<UpdateProductoCommand, ProductoDto?>
{
    public async Task<ProductoDto?> HandleAsync(UpdateProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (producto is null)
        {
            return null;
        }

        ProductoMapper.UpdateEntity(producto, request);

        await repository.UpdateAsync(producto, cancellationToken);
        return ProductoMapper.ToDto(producto);
    }
}
