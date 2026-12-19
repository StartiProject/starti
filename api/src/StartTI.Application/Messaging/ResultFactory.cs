using StartTI.Domain.Common;

namespace StartTI.Application.Messaging;

/// <summary>Cria a falha do tipo de resposta certo (<see cref="Result"/> ou <see cref="Result{T}"/>) a partir de um erro.</summary>
internal static class ResultFactory
{
    public static TResponse Failure<TResponse>(Error error)
        where TResponse : Result
    {
        if (typeof(TResponse) == typeof(Result))
            return (TResponse)Result.Failure(error);

        var failure = typeof(TResponse).GetMethod(nameof(Result.Failure), [typeof(Error)])!;
        return (TResponse)failure.Invoke(null, [error])!;
    }
}
