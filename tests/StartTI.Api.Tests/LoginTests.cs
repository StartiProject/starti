using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace StartTI.Api.Tests;

public sealed class LoginTests(PostgresFixture database) : IntegrationTest(database)
{
    private static readonly Uri Login = new("/api/auth/login", UriKind.Relative);

    [Fact]
    public async Task Correct_credentials_start_a_session()
    {
        var client = Factory.CreateBrowserClient();
        await client.PostAsJsonAsync(new Uri("/api/auth/register", UriKind.Relative), RegisterBody());

        var response = await Factory.CreateBrowserClient().PostAsJsonAsync(Login, new { email = "ANA@example.com", password = ValidPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Ana Silva", (await ReadAuth(response)).User.Name);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("startti_refresh=", StringComparison.Ordinal));
        Assert.Equal(1L, await Scalar<long>("select count(*) from audit_events where type = 'login_succeeded'"));
    }

    [Fact]
    public async Task Wrong_password_and_unknown_email_get_the_same_answer()
    {
        await Factory.CreateBrowserClient().PostAsJsonAsync(new Uri("/api/auth/register", UriKind.Relative), RegisterBody());
        var client = Factory.CreateBrowserClient();

        var wrongPassword = await client.PostAsJsonAsync(Login, new { email = "ana@example.com", password = "errada123" });
        var unknownEmail = await client.PostAsJsonAsync(Login, new { email = "ninguem@example.com", password = ValidPassword });

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail.StatusCode);
        var first = await wrongPassword.Content.ReadFromJsonAsync<ProblemDetails>();
        var second = await unknownEmail.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("E-mail ou senha incorretos.", first!.Title);
        Assert.Equal(first.Title, second!.Title);
        Assert.False(wrongPassword.Headers.Contains("Set-Cookie"));

        Assert.Equal(2L, await Scalar<long>("select count(*) from audit_events where type = 'login_failed'"));
        Assert.Equal(1L, await Scalar<long>("select count(*) from audit_events where type = 'login_failed' and user_id is null"));
    }
}

public sealed class LoginRateLimitTests(PostgresFixture database) : IntegrationTest(database)
{
    protected override StartTIApiFactory CreateFactory() => new(Database.ConnectionString, loginPermitLimit: 5);

    [Fact]
    public async Task Sixth_attempt_in_a_minute_is_refused()
    {
        var client = Factory.CreateBrowserClient();
        var body = new { email = "ana@example.com", password = "errada123" };

        for (var attempt = 1; attempt <= 5; attempt++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync(new Uri("/api/auth/login", UriKind.Relative), body)).StatusCode);

        var sixth = await client.PostAsJsonAsync(new Uri("/api/auth/login", UriKind.Relative), body);

        Assert.Equal(HttpStatusCode.TooManyRequests, sixth.StatusCode);
        var problem = await sixth.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Muitas tentativas, aguarde um minuto.", problem!.Title);
    }
}
