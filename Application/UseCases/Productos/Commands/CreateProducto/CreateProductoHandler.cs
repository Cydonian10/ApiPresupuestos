using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Productos;
using ApiPresupuestos.Application.Mappers.Productos;
using ApiPresupuestos.Application.Repositories.Productos;

namespace ApiPresupuestos.Application.UseCases.Productos.Commands.CreateProducto;

public sealed class CreateProductoHandler(IProductoRepository repository)
    : IRequestHandler<CreateProductoCommand, ProductoDto>
{
    public async Task<ProductoDto> HandleAsync(CreateProductoCommand request, CancellationToken cancellationToken)
    {
        var producto = ProductoMapper.ToEntity(request);

        await repository.CreateAsync(producto, cancellationToken);
        return ProductoMapper.ToDto(producto);
    }
}
