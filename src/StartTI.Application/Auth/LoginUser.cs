using FluentValidation;
using StartTI.Application.Abstractions;
using StartTI.Application.Messaging;
using StartTI.Domain.Auditing;
using StartTI.Domain.Common;
using StartTI.Domain.Users;

namespace StartTI.Application.Auth;

public sealed record LoginUser(string Email, string Password) : IRequest<Result<AuthResult>>
{
    public override string ToString() => nameof(LoginUser);
}

internal sealed class LoginUserValidator : AbstractValidator<LoginUser>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Informe o e-mail.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Informe a senha.");
    }
}

internal sealed class LoginUserHandler(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    SessionIssuer sessions,
    IAuditLog auditLog,
    IUnitOfWork unitOfWork) : IRequestHandler<LoginUser, Result<AuthResult>>
{
    // Hash de uma senha qualquer: verificar contra ele quando o e-mail não existe deixa o tempo de resposta
    // igual ao de uma senha errada, para não revelar quais e-mails estão cadastrados.
    private static string? dummyHash;

    public async Task<Result<AuthResult>> Handle(LoginUser request, CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);
        var user = email.IsSuccess ? await users.GetByEmailAsync(email.Value, cancellationToken).ConfigureAwait(false) : null;

        if (user is null)
        {
            passwordHasher.Verify(dummyHash ??= passwordHasher.Hash("startti-dummy-password-1"), request.Password);
            return await Reject(null, "unknown_email", cancellationToken).ConfigureAwait(false);
        }

        var check = passwordHasher.Verify(user.PasswordHash, request.Password);
        if (check == PasswordCheck.Failed)
            return await Reject(user.Id, "wrong_password", cancellationToken).ConfigureAwait(false);

        if (check == PasswordCheck.SucceededRehashNeeded)
            user.UpgradePasswordHash(passwordHasher.Hash(request.Password));

        var session = sessions.StartSession(user);
        auditLog.Record(AuditEventType.LoginSucceeded, user.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return session;
    }

    private async Task<Result<AuthResult>> Reject(Guid? userId, string reason, CancellationToken cancellationToken)
    {
        auditLog.Record(AuditEventType.LoginFailed, userId, new Dictionary<string, string> { ["reason"] = reason });
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return AuthErrors.InvalidCredentials;
    }
}
