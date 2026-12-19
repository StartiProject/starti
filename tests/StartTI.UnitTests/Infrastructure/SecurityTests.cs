using Microsoft.Extensions.Options;
using StartTI.Application.Abstractions;
using StartTI.Infrastructure.Auth;

namespace StartTI.UnitTests.Infrastructure;

public sealed class SecurityTests
{
    [Fact]
    public void Password_hash_is_not_the_password_and_verifies_only_the_right_one()
    {
        var hasher = new PasswordHasherAdapter();

        var hash = hasher.Hash("senha123");

        Assert.DoesNotContain("senha123", hash, StringComparison.Ordinal);
        Assert.Equal(PasswordCheck.Succeeded, hasher.Verify(hash, "senha123"));
        Assert.Equal(PasswordCheck.Failed, hasher.Verify(hash, "senha124"));
    }

    [Fact]
    public void Refresh_tokens_are_random_and_only_their_sha256_is_kept()
    {
        var generator = new RefreshTokenGenerator(Options.Create(new JwtOptions()));

        var first = generator.Generate();
        var second = generator.Generate();

        Assert.NotEqual(first.Value, second.Value);
        Assert.Equal(64, first.Hash.Length);
        Assert.Equal(first.Hash, generator.Hash(first.Value));
        Assert.DoesNotContain(first.Value, first.Hash, StringComparison.Ordinal);
    }
}
