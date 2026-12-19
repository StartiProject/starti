using StartTI.Domain.Users;

namespace StartTI.UnitTests.Domain;

public sealed class UserTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);
    private static readonly Email AnyEmail = Email.Create("ana@example.com").Value;

    [Fact]
    public void Register_normalizes_the_name_and_records_the_consent()
    {
        var user = User.Register("  Ana   Maria  Silva ", AnyEmail, "hash", "2026-12", Now);

        Assert.True(user.IsSuccess);
        Assert.Equal("Ana Maria Silva", user.Value.Name);
        Assert.Equal("Ana", user.Value.FirstName);
        var consent = Assert.Single(user.Value.Consents);
        Assert.Equal("2026-12", consent.TermsVersion);
        Assert.Equal(Now, consent.AcceptedAt);
        Assert.Equal(user.Value.Id, consent.UserId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Register_rejects_an_empty_name(string? name)
    {
        var user = User.Register(name, AnyEmail, "hash", "2026-12", Now);

        Assert.False(user.IsSuccess);
        Assert.Equal("name", Assert.Single(user.Error.Fields).Key);
    }

    [Fact]
    public void Register_rejects_a_name_longer_than_the_limit()
    {
        var user = User.Register(new string('a', User.NameMaxLength + 1), AnyEmail, "hash", "2026-12", Now);

        Assert.False(user.IsSuccess);
    }
}
