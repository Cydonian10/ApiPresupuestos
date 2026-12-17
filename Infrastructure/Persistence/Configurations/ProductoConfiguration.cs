using ApiPresupuestos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiPresupuestos.Infrastructure.Persistence.Configurations;

public sealed class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Productos", table =>
            table.HasCheckConstraint("CK_Productos_Precio", "\"Precio\" >= 0"));
        builder.HasKey(producto => producto.Id);
        builder.Property(producto => producto.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(producto => producto.Descripcion).HasMaxLength(500);
        builder.Property(producto => producto.Precio).HasPrecision(18, 2);
    }
}
