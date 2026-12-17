namespace ApiPresupuestos.Application.Common.Mediator;

internal sealed class Mediator(IServiceProvider services) : IMediator
{
    public Task<TResponse> SendAsync<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        // Dos solicitudes pueden devolver el mismo DTO. Su tipo es la clave que las distingue.
        var dispatcher = services.GetRequiredKeyedService<IDispatcher<TResponse>>(request.GetType());
        return dispatcher.DispatchAsync(request, cancellationToken);
    }
}

// Este adaptador permite llamar al handler con el tipo concreto que espera.
internal interface IDispatcher<TResponse>
{
    Task<TResponse> DispatchAsync(IRequest<TResponse> request, CancellationToken cancellationToken);
}

internal sealed class Dispatcher<TRequest, TResponse>(IRequestHandler<TRequest, TResponse> handler)
    : IDispatcher<TResponse> where TRequest : IRequest<TResponse>
{
    public Task<TResponse> DispatchAsync(IRequest<TResponse> request, CancellationToken cancellationToken) =>
        handler.HandleAsync((TRequest)request, cancellationToken);
}
