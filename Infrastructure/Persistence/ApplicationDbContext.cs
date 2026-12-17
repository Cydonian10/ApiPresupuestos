using ApiPresupuestos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiPresupuestos.Infrastructure.Persistence;

/// <summary>Contexto de persistencia de la aplicación.</summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    /// <summary>Tareas registradas.</summary>
    public DbSet<Todo> Todos => Set<Todo>();

    public DbSet<Producto> Productos => Set<Producto>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
