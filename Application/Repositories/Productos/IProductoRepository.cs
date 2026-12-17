using ApiPresupuestos.Domain.Entities;

namespace ApiPresupuestos.Application.Repositories.Productos;

public interface IProductoRepository
{
    Task<IReadOnlyList<Producto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Producto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task CreateAsync(Producto producto, CancellationToken cancellationToken = default);
    Task UpdateAsync(Producto producto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Producto producto, CancellationToken cancellationToken = default);
}
