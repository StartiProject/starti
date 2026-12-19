using FluentValidation;
using Microsoft.Extensions.Options;
using StartTI.Application.Abstractions;
using StartTI.Application.Auth;
using StartTI.Application.Messaging;
using StartTI.Domain.Auditing;
using StartTI.Domain.Common;

namespace StartTI.Application.Users;

public sealed record GetCurrentUser(Guid UserId) : IRequest<Result<AuthenticatedUser>>;

internal sealed class GetCurrentUserHandler(IUserRepository users, IOptions<TermsOptions> terms)
    : IRequestHandler<GetCurrentUser, Result<AuthenticatedUser>>
{
    public async Task<Result<AuthenticatedUser>> Handle(GetCurrentUser request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        return user is null ? AuthErrors.InvalidSession : AuthenticatedUser.From(user, terms.Value.CurrentVersion);
    }
}

/// <summary>Aceite de uma nova versão dos termos por quem já tem conta (US-13).</summary>
public sealed record AcceptTerms(Guid UserId, string TermsVersion) : IRequest<Result<AuthenticatedUser>>;

internal sealed class AcceptTermsValidator : AbstractValidator<AcceptTerms>
{
    public AcceptTermsValidator(IOptions<TermsOptions> terms)
    {
        RuleFor(x => x.TermsVersion).Equal(terms.Value.CurrentVersion)
            .WithMessage("Aceite a versão atual dos termos de uso e da política de privacidade.");
    }
}

internal sealed class AcceptTermsHandler(
    IUserRepository users,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork,
    IOptions<TermsOptions> terms,
    TimeProvider timeProvider) : IRequestHandler<AcceptTerms, Result<AuthenticatedUser>>
{
    public async Task<Result<AuthenticatedUser>> Handle(AcceptTerms request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        if (user is null)
            return AuthErrors.InvalidSession;

        if (user.AcceptTerms(request.TermsVersion, timeProvider.GetUtcNow()))
        {
            auditLog.Record(AuditEventType.TermsAccepted, user.Id,
                new Dictionary<string, string> { ["termsVersion"] = request.TermsVersion });
            await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return AuthenticatedUser.From(user, terms.Value.CurrentVersion);
    }
}
