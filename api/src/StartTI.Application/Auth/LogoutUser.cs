using StartTI.Application.Abstractions;
using StartTI.Application.Messaging;
using StartTI.Domain.Auditing;
using StartTI.Domain.Common;

namespace StartTI.Application.Auth;

/// <summary>Encerra a sessão deste navegador. Sempre tem sucesso: sair sem sessão válida não é erro.</summary>
public sealed record LogoutUser(string? RefreshToken) : IRequest<Result>
{
    public override string ToString() => nameof(LogoutUser);
}

internal sealed class LogoutUserHandler(
    IRefreshTokenRepository refreshTokens,
    IRefreshTokenGenerator generator,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<LogoutUser, Result>
{
    public async Task<Result> Handle(LogoutUser request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Result.Success();

        var token = await refreshTokens.GetByHashAsync(generator.Hash(request.RefreshToken), cancellationToken).ConfigureAwait(false);
        if (token is null || token.IsRevoked)
            return Result.Success();

        await refreshTokens.RevokeFamilyAsync(token.FamilyId, timeProvider.GetUtcNow(), cancellationToken).ConfigureAwait(false);
        auditLog.Record(AuditEventType.Logout, token.UserId);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
