using Microsoft.Extensions.Options;
using StartTI.Application.Abstractions;
using StartTI.Domain.Users;

namespace StartTI.Application.Auth;

/// <summary>Emite o par token de acesso + token de renovação para um usuário. Compartilhado pelos casos de uso.</summary>
internal sealed class SessionIssuer(
    IAccessTokenService accessTokens,
    IRefreshTokenGenerator refreshTokens,
    IRefreshTokenRepository refreshTokenRepository,
    IOptions<TermsOptions> terms,
    TimeProvider timeProvider)
{
    public AuthResult StartSession(User user)
    {
        var refresh = refreshTokens.Generate();
        var token = RefreshToken.Issue(user.Id, refresh.Hash, timeProvider.GetUtcNow(), refreshTokens.Lifetime);
        refreshTokenRepository.Add(token);
        return Build(user, refresh.Value, token);
    }

    public AuthResult ContinueSession(User user, RefreshToken current)
    {
        var refresh = refreshTokens.Generate();
        var next = current.Rotate(refresh.Hash, timeProvider.GetUtcNow(), refreshTokens.Lifetime);
        refreshTokenRepository.Add(next);
        return Build(user, refresh.Value, next);
    }

    private AuthResult Build(User user, string refreshValue, RefreshToken token)
    {
        var access = accessTokens.Create(user);
        return new AuthResult(
            access.Value,
            access.ExpiresAt,
            refreshValue,
            token.ExpiresAt,
            AuthenticatedUser.From(user, terms.Value.CurrentVersion));
    }
}
