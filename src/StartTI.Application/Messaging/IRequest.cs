using System.Diagnostics.CodeAnalysis;
using StartTI.Domain.Common;

namespace StartTI.Application.Messaging;

/// <summary>
/// Um caso de uso (comando ou consulta). Todo caso de uso devolve <see cref="Result"/> ou <see cref="Result{T}"/>,
/// o que permite ao pipeline transformar falhas de validação em resultado sem lançar exceção.
/// </summary>
public interface IRequest<TResponse>
    where TResponse : Result;

public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}

[SuppressMessage("Naming", "CA1711", Justification = "Mesmo nome do MediatR, para a troca ser transparente.")]
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

/// <summary>Comportamento que envolve todos os casos de uso (validação, log). Executa na ordem de registro.</summary>
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken);
}

public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        where TResponse : Result;
}
