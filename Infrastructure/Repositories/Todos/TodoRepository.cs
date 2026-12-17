using ApiPresupuestos.Domain.Entities;
using ApiPresupuestos.Application.Repositories.Todos;
using ApiPresupuestos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ApiPresupuestos.Infrastructure.Repositories.Todos;

/// <summary>Persistencia de tareas mediante Entity Framework Core.</summary>
public class TodoRepository(ApplicationDbContext context) : ITodoRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Todos.AsNoTracking().ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Todos.FirstOrDefaultAsync(todo => todo.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task CreateAsync(Todo todo, CancellationToken cancellationToken = default)
    {
        context.Todos.Add(todo);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Todo todo, CancellationToken cancellationToken = default)
    {
        context.Todos.Update(todo);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(Todo todo, CancellationToken cancellationToken = default)
    {
        context.Todos.Remove(todo);
        await context.SaveChangesAsync(cancellationToken);
    }
}
