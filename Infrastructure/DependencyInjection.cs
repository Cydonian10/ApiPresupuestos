using ApiPresupuestos.Application.Repositories.Productos;
using ApiPresupuestos.Application.Repositories.Todos;
using ApiPresupuestos.Infrastructure.Persistence;
using ApiPresupuestos.Infrastructure.Repositories.Productos;
using ApiPresupuestos.Infrastructure.Repositories.Todos;
using Microsoft.EntityFrameworkCore;

namespace ApiPresupuestos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta la cadena de conexión DefaultConnection.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<ITodoRepository, TodoRepository>();
        services.AddScoped<IProductoRepository, ProductoRepository>();
        return services;
    }
}
