using StartTI.Application.Abstractions;
using StartTI.Application.Messaging;
using StartTI.Domain.Auditing;
using StartTI.Domain.Common;

namespace StartTI.Application.Auth;

public sealed record RefreshSession(string? RefreshToken) : IRequest<Result<AuthResult>>
{
    public override string ToString() => nameof(RefreshSession);
}

internal sealed class RefreshSessionHandler(
    IRefreshTokenRepository refreshTokens,
    IRefreshTokenGenerator generator,
    IUserRepository users,
    SessionIssuer sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<RefreshSession, Result<AuthResult>>
{
    public async Task<Result<AuthResult>> Handle(RefreshSession request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return AuthErrors.InvalidSession;

        var current = await refreshTokens.GetByHashAsync(generator.Hash(request.RefreshToken), cancellationToken).ConfigureAwait(false);
        if (current is null)
            return AuthErrors.InvalidSession;

        var now = timeProvider.GetUtcNow();

        if (current.WasRotated)
        {
            // Um token já trocado foi usado de novo: alguém tem uma cópia. Encerra a sessão inteira.
            await refreshTokens.RevokeFamilyAsync(current.FamilyId, now, cancellationToken).ConfigureAwait(false);
            auditLog.Record(AuditEventType.RefreshReuseDetected, current.UserId);
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return AuthErrors.InvalidSession;
        }

        if (!current.IsActive(now))
            return AuthErrors.InvalidSession;

        var user = await users.GetByIdAsync(current.UserId, cancellationToken).ConfigureAwait(false);
        if (user is null)
            return AuthErrors.InvalidSession;

        var session = sessions.ContinueSession(user, current);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return session;
    }
}
