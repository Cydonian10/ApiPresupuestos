namespace ApiPresupuestos.Application.Common.Mediator;

/// <summary>Ejecuta un caso de uso para una solicitud concreta.</summary>
public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
