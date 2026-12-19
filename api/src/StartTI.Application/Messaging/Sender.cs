using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using StartTI.Domain.Common;

namespace StartTI.Application.Messaging;

/// <summary>
/// Mediador mínimo: encontra o handler do caso de uso e o executa dentro dos behaviors.
/// Substitui o MediatR, cuja licença deixou de ser permissiva na v13 (ver ADR 0006).
/// </summary>
internal sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    private static readonly ConcurrentDictionary<Type, object> Invokers = new();

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        where TResponse : Result
    {
        ArgumentNullException.ThrowIfNull(request);

        var invoker = (RequestInvoker<TResponse>)Invokers.GetOrAdd(
            request.GetType(),
            static requestType => Activator.CreateInstance(
                typeof(RequestInvoker<,>).MakeGenericType(requestType, typeof(TResponse)))!);

        return invoker.Invoke(request, serviceProvider, cancellationToken);
    }
}

internal abstract class RequestInvoker<TResponse>
    where TResponse : Result
{
    public abstract Task<TResponse> Invoke(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

internal sealed class RequestInvoker<TRequest, TResponse> : RequestInvoker<TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public override Task<TResponse> Invoke(object request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var typedRequest = (TRequest)request;
        var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        RequestHandlerDelegate<TResponse> pipeline = () => handler.Handle(typedRequest, cancellationToken);

        // O primeiro behavior registrado fica por fora: envolve todos os outros.
        foreach (var behavior in serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>().Reverse())
        {
            var next = pipeline;
            pipeline = () => behavior.Handle(typedRequest, next, cancellationToken);
        }

        return pipeline();
    }
}
