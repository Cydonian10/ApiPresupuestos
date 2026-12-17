using ApiPresupuestos.Application.Dtos.Productos;
using ApiPresupuestos.Application.UseCases.Productos.Commands.CreateProducto;
using ApiPresupuestos.Application.UseCases.Productos.Commands.UpdateProducto;
using ApiPresupuestos.Domain.Entities;

namespace ApiPresupuestos.Application.Mappers.Productos;

public static class ProductoMapper
{
    public static Producto ToEntity(CreateProductoCommand command) => new()
    {
        Nombre = command.Nombre,
        Descripcion = command.Descripcion,
        Precio = command.Precio
    };

    public static void UpdateEntity(Producto producto, UpdateProductoCommand command)
    {
        producto.Nombre = command.Nombre;
        producto.Descripcion = command.Descripcion;
        producto.Precio = command.Precio;
    }

    public static ProductoDto ToDto(Producto producto) =>
        new(producto.Id, producto.Nombre, producto.Descripcion, producto.Precio);
}
