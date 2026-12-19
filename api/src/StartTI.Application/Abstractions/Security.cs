using StartTI.Domain.Users;

namespace StartTI.Application.Abstractions;

public enum PasswordCheck
{
    Failed,
    Succeeded,

    /// <summary>Senha correta, mas o hash usa parâmetros antigos e deve ser refeito.</summary>
    SucceededRehashNeeded,
}

public interface IPasswordHasher
{
    string Hash(string password);

    PasswordCheck Verify(string passwordHash, string password);
}

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);

public interface IAccessTokenService
{
    AccessToken Create(User user);
}

public sealed record GeneratedRefreshToken(string Value, string Hash);

public interface IRefreshTokenGenerator
{
    TimeSpan Lifetime { get; }

    GeneratedRefreshToken Generate();

    string Hash(string token);
}
