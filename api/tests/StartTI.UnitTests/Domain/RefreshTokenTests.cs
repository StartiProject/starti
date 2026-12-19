using StartTI.Domain.Users;

namespace StartTI.UnitTests.Domain;

public sealed class RefreshTokenTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Week = TimeSpan.FromDays(7);

    [Fact]
    public void Issued_token_is_active_until_it_expires()
    {
        var token = RefreshToken.Issue(Guid.NewGuid(), "hash-1", Now, Week);

        Assert.True(token.IsActive(Now));
        Assert.True(token.IsActive(Now + Week - TimeSpan.FromSeconds(1)));
        Assert.False(token.IsActive(Now + Week));
    }

    [Fact]
    public void Rotate_revokes_the_current_token_and_keeps_the_family()
    {
        var current = RefreshToken.Issue(Guid.NewGuid(), "hash-1", Now, Week);
        var later = Now.AddHours(1);

        var next = current.Rotate("hash-2", later, Week);

        Assert.False(current.IsActive(later));
        Assert.Equal(later, current.RevokedAt);
        Assert.Equal(next.Id, current.ReplacedById);
        Assert.True(current.WasRotated);
        Assert.False(next.WasRotated);
        Assert.Equal(current.FamilyId, next.FamilyId);
        Assert.Equal(current.UserId, next.UserId);
        Assert.Equal(later + Week, next.ExpiresAt);
    }

    [Fact]
    public void Rotate_refuses_a_revoked_token()
    {
        var current = RefreshToken.Issue(Guid.NewGuid(), "hash-1", Now, Week);
        current.Rotate("hash-2", Now, Week);

        Assert.Throws<InvalidOperationException>(() => current.Rotate("hash-3", Now, Week));
    }

    [Fact]
    public void Rotate_refuses_an_expired_token()
    {
        var current = RefreshToken.Issue(Guid.NewGuid(), "hash-1", Now, Week);

        Assert.Throws<InvalidOperationException>(() => current.Rotate("hash-2", Now + Week, Week));
    }

    [Fact]
    public void Revoke_keeps_the_first_revocation_date()
    {
        var token = RefreshToken.Issue(Guid.NewGuid(), "hash-1", Now, Week);

        token.Revoke(Now);
        token.Revoke(Now.AddHours(1));

        Assert.Equal(Now, token.RevokedAt);
        Assert.False(token.WasRotated);
    }
}
