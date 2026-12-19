using System.Diagnostics;
using Microsoft.Extensions.Logging;
using StartTI.Application.Messaging;
using StartTI.Domain.Common;

namespace StartTI.Application.Behaviors;

/// <summary>Registra o nome do caso de uso, a duração e o código do erro, sem o conteúdo da requisição.</summary>
internal sealed partial class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        var started = Stopwatch.GetTimestamp();
        var response = await next().ConfigureAwait(false);
        var elapsed = Stopwatch.GetElapsedTime(started).TotalMilliseconds;

        if (response.IsSuccess)
            LogSucceeded(logger, typeof(TRequest).Name, elapsed);
        else
            LogFailed(logger, typeof(TRequest).Name, response.Error.Code, elapsed);

        return response;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Caso de uso {UseCase} concluído em {ElapsedMs:0.0} ms")]
    private static partial void LogSucceeded(ILogger logger, string useCase, double elapsedMs);

    [LoggerMessage(Level = LogLevel.Information, Message = "Caso de uso {UseCase} falhou com {ErrorCode} em {ElapsedMs:0.0} ms")]
    private static partial void LogFailed(ILogger logger, string useCase, string errorCode, double elapsedMs);
}
