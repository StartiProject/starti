namespace StartTI.Application.Auth;

public sealed record AuthenticatedUser(Guid Id, string Name, string Email);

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
