using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;
using ApiPresupuestos.Application.Mappers.Productos;
using ApiPresupuestos.Application.Repositories.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Queries.ListProductos;

public sealed class ListProductosHandler(IProductoRepository repository)
    : IRequestHandler<ListProductosQuery, IReadOnlyList<ProductoDto>>
{
    public async Task<IReadOnlyList<ProductoDto>> HandleAsync(ListProductosQuery request, CancellationToken cancellationToken)
    {
        var productos = await repository.GetAllAsync(cancellationToken);
        return productos.Select(ProductoMapper.ToDto).ToArray();
    }
}
