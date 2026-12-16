using ApiPresupuestos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiPresupuestos.Infrastructure.Persistence.Configurations;

/// <summary>Configuración de persistencia de las tareas.</summary>
public class TodoConfiguration : IEntityTypeConfiguration<Todo>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Todo> builder)
    {
        builder.ToTable("Todos");
        builder.HasKey(todo => todo.Id);
        builder.Property(todo => todo.Title).IsRequired();
        builder.Ignore(todo => todo.Completed);
    }
}
