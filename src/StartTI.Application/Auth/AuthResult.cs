namespace StartTI.Application.Auth;

/// <summary>Pessoa logada. <see cref="PendingTermsVersion"/> é a versão dos termos que ela ainda precisa aceitar (US-13).</summary>
public sealed record AuthenticatedUser(Guid Id, string Name, string Email, string? PendingTermsVersion)
{
    internal static AuthenticatedUser From(Domain.Users.User user, string currentTermsVersion) =>
        new(user.Id, user.Name, user.Email.Value, user.HasAccepted(currentTermsVersion) ? null : currentTermsVersion);
}

/// <summary>
/// Sessão emitida por cadastro, login ou renovação. O token de renovação em texto só existe aqui:
/// a API o coloca no cookie e ele nunca é guardado nem logado.
/// </summary>
public sealed record AuthResult(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    AuthenticatedUser User)
{
    public override string ToString() => $"AuthResult {{ User = {User.Id} }}";
}
