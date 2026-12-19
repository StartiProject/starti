using StartTI.Domain.Users;

namespace StartTI.UnitTests.Domain;

public sealed class EmailTests
{
    [Theory]
    [InlineData("  Ana.Silva@Example.COM ", "ana.silva@example.com")]
    [InlineData("joao+startti@mail.com.br", "joao+startti@mail.com.br")]
    public void Create_normalizes_valid_emails(string input, string expected)
    {
        var email = Email.Create(input);

        Assert.True(email.IsSuccess);
        Assert.Equal(expected, email.Value.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("sem-arroba")]
    [InlineData("ana@")]
    [InlineData("ana@localhost")]
    [InlineData("Ana Silva <ana@example.com>")]
    public void Create_rejects_invalid_emails(string? input)
    {
        var email = Email.Create(input);

        Assert.False(email.IsSuccess);
        Assert.Equal("email", Assert.Single(email.Error.Fields).Key);
    }

    [Fact]
    public void Masked_hides_the_local_part_and_ToString_never_shows_the_full_email()
    {
        var email = Email.Create("ana@example.com").Value;

        Assert.Equal("a***@example.com", email.Masked());
        Assert.Equal("a***@example.com", email.ToString());
    }
}
