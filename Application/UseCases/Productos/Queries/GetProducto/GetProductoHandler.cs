using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;
using ApiPresupuestos.Application.Mappers.Productos;
using ApiPresupuestos.Application.Repositories.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Queries.GetProducto;

public sealed class GetProductoHandler(IProductoRepository repository)
    : IRequestHandler<GetProductoQuery, ProductoDto?>
{
    public async Task<ProductoDto?> HandleAsync(GetProductoQuery request, CancellationToken cancellationToken)
    {
        var producto = await repository.GetByIdAsync(request.Id, cancellationToken);
        return producto is null ? null : ProductoMapper.ToDto(producto);
    }
}
