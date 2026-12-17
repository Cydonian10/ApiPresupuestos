using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Presentations.Validations.Todos;
using FluentValidation;

namespace ApiPresupuestos.Presentations;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddOpenApi();
        services.AddScoped<IValidator<CreateTodoDto>, CreateTodoValidator>();
        services.AddScoped<IValidator<UpdateTodoDto>, UpdateTodoValidator>();
        return services;
    }
}
