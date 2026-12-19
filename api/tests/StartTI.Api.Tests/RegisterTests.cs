using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace StartTI.Api.Tests;

public sealed class RegisterTests(PostgresFixture database) : IntegrationTest(database)
{
    private static readonly Uri Register = new("/api/auth/register", UriKind.Relative);

    [Fact]
    public async Task Creates_the_account_starts_a_session_and_audits_registration_and_consent()
    {
        var response = await Factory.CreateBrowserClient().PostAsJsonAsync(Register, RegisterBody(email: "  Ana@Example.com "));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var auth = await ReadAuth(response);
        Assert.False(string.IsNullOrEmpty(auth.AccessToken));
        Assert.Equal("ana@example.com", auth.User.Email);
        Assert.Equal("Ana Silva", auth.User.Name);

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("startti_refresh=", cookie, StringComparison.Ordinal);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/auth", cookie, StringComparison.OrdinalIgnoreCase);

        Assert.Equal(TermsVersion, await Scalar<string>("select terms_version from consents"));
        Assert.NotEqual(ValidPassword, await Scalar<string>("select password_hash from users"));
        Assert.Equal(1L, await Scalar<long>("select count(*) from audit_events where type = 'user_registered'"));
        Assert.Equal(TermsVersion, await Scalar<string>("select details->>'termsVersion' from audit_events where type = 'terms_accepted'"));
    }

    [Fact]
    public async Task Duplicate_email_gets_a_generic_conflict()
    {
        var client = Factory.CreateBrowserClient();
        await client.PostAsJsonAsync(Register, RegisterBody());

        var response = await client.PostAsJsonAsync(Register, RegisterBody(email: "ANA@example.com"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Não foi possível criar a conta com esses dados.", problem!.Title);
    }

    [Theory]
    [InlineData("curta1", "password")]
    [InlineData("somenteletras", "password")]
    [InlineData("12345678", "password")]
    public async Task Weak_password_is_rejected_on_the_field(string password, string field)
    {
        var response = await Factory.CreateBrowserClient().PostAsJsonAsync(Register, RegisterBody(password: password));

        await AssertFieldError(response, field);
    }

    [Fact]
    public async Task Not_declaring_adulthood_is_rejected()
    {
        var body = new { name = "Ana", email = "ana@example.com", password = ValidPassword, isAdult = false, acceptedTermsVersion = TermsVersion };

        var response = await Factory.CreateBrowserClient().PostAsJsonAsync(Register, body);

        await AssertFieldError(response, "isAdult");
    }

    [Fact]
    public async Task Outdated_terms_version_is_rejected()
    {
        var body = new { name = "Ana", email = "ana@example.com", password = ValidPassword, isAdult = true, acceptedTermsVersion = "2025-01" };

        var response = await Factory.CreateBrowserClient().PostAsJsonAsync(Register, body);

        await AssertFieldError(response, "acceptedTermsVersion");
    }

    [Fact]
    public async Task Missing_fields_get_portuguese_messages_per_field()
    {
        var response = await Factory.CreateBrowserClient().PostAsJsonAsync(Register, new { });

        var problem = await AssertFieldError(response, "name");
        Assert.Contains("email", problem.Errors.Keys);
        Assert.Contains("password", problem.Errors.Keys);
        Assert.Equal(0L, await Scalar<long>("select count(*) from users"));
    }

    private static async Task<ValidationProblemDetails> AssertFieldError(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains(field, problem.Errors.Keys);
        return problem;
    }
}
