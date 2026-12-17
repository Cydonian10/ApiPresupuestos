using ApiPresupuestos.Application.Common.Mediator;

namespace ApiPresupuestos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMediator, Mediator>();

        // Buscamos los tipos una sola vez, al iniciar la API.
        var types = typeof(IMediator).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && !type.ContainsGenericParameters)
            .ToArray();

        foreach (var request in types)
        {
            foreach (var contract in request.GetInterfaces())
            {
                if (!contract.IsGenericType || contract.GetGenericTypeDefinition() != typeof(IRequest<>))
                    continue;

                var response = contract.GetGenericArguments()[0];
                RegisterHandler(services, types, request, response);
            }
        }

        return services;
    }

    private static void RegisterHandler(IServiceCollection services, Type[] types, Type request, Type response)
    {
        var contract = typeof(IRequestHandler<,>).MakeGenericType(request, response);
        var handlers = types.Where(contract.IsAssignableFrom).ToArray();

        if (handlers.Length != 1)
            throw new InvalidOperationException(
                $"Se esperaba un único handler para {request.Name}. Se encontraron {handlers.Length}.");

        services.AddScoped(contract, handlers[0]);
        services.AddKeyedScoped(
            typeof(IDispatcher<>).MakeGenericType(response),
            request,
            typeof(Dispatcher<,>).MakeGenericType(request, response));
    }
}
