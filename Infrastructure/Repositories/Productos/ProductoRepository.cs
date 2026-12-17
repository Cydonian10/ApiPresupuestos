using ApiPresupuestos.Domain.Entities;
using ApiPresupuestos.Application.Repositories.Productos;
using ApiPresupuestos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ApiPresupuestos.Infrastructure.Repositories.Productos;

public sealed class ProductoRepository(ApplicationDbContext context) : IProductoRepository
{
    public async Task<IReadOnlyList<Producto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Productos.AsNoTracking()
            .OrderBy(producto => producto.Nombre)
            .ThenBy(producto => producto.Id)
            .ToListAsync(cancellationToken);

    public Task<Producto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Productos.AsNoTracking().FirstOrDefaultAsync(producto => producto.Id == id, cancellationToken);

    public async Task CreateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        context.Productos.Add(producto);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        context.Productos.Update(producto);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Producto producto, CancellationToken cancellationToken = default)
    {
        context.Productos.Remove(producto);
        await context.SaveChangesAsync(cancellationToken);
    }
}
