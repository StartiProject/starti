using System.Net;
using System.Net.Http.Json;
using StartTI.Api.Controllers;

namespace StartTI.Api.Tests;

public sealed class SessionTests(PostgresFixture database) : IntegrationTest(database)
{
    private static readonly Uri Refresh = new("/api/auth/refresh", UriKind.Relative);
    private static readonly Uri Logout = new("/api/auth/logout", UriKind.Relative);
    private static readonly Uri Me = new("/api/me", UriKind.Relative);

    [Fact]
    public async Task Me_requires_a_valid_access_token()
    {
        var client = Factory.CreateBrowserClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Me)).StatusCode);

        var auth = await ReadAuth(await client.PostAsJsonAsync(new Uri("/api/auth/register", UriKind.Relative), RegisterBody()));
        UseBearer(client, auth.AccessToken);
        var me = await client.GetFromJsonAsync<UserResponse>(Me);
        Assert.Equal("ana@example.com", me!.Email);

        UseBearer(client, auth.AccessToken[..^4] + "AAAA");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Me)).StatusCode);
    }

    [Fact]
    public async Task Refresh_rotates_the_cookie_and_returns_a_new_access_token()
    {
        var client = Factory.CreateBrowserClient();
        var register = await client.PostAsJsonAsync(new Uri("/api/auth/register", UriKind.Relative), RegisterBody());
        var firstCookie = RefreshCookieValue(register);

        var response = await client.PostAsync(Refresh, null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEqual(firstCookie, RefreshCookieValue(response));
        var auth = await ReadAuth(response);
        UseBearer(client, auth.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(Me)).StatusCode);
        Assert.Equal(1L, await Scalar<long>("select count(*) from refresh_tokens where revoked_at is null"));
    }

    [Fact]
    public async Task Reusing_an_old_refresh_token_revokes_the_whole_session()
    {
        var client = Factory.CreateBrowserClient();
        var register = await client.PostAsJsonAsync(new Uri("/api/auth/register", UriKind.Relative), RegisterBody());
        var stolen = RefreshCookieValue(register);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsync(Refresh, null)).StatusCode);

        var attacker = Factory.CreateBrowserClient();
        attacker.DefaultRequestHeaders.Add("Cookie", $"startti_refresh={stolen}");
        Assert.Equal(HttpStatusCode.Unauthorized, (await attacker.PostAsync(Refresh, null)).StatusCode);

        // O dono legítimo também perde a sessão: não dá para saber qual dos dois é o invasor.
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync(Refresh, null)).StatusCode);
        Assert.Equal(0L, await Scalar<long>("select count(*) from refresh_tokens where revoked_at is null"));
        Assert.Equal(1L, await Scalar<long>("select count(*) from audit_events where type = 'refresh_reuse_detected'"));
    }

    [Fact]
    public async Task Logout_ends_the_session_and_is_audited()
    {
        var client = Factory.CreateBrowserClient();
        await client.PostAsJsonAsync(new Uri("/api/auth/register", UriKind.Relative), RegisterBody());

        var logout = await client.PostAsync(Logout, null);

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync(Refresh, null)).StatusCode);
        Assert.Equal(1L, await Scalar<long>("select count(*) from audit_events where type = 'logout'"));
    }

    [Fact]
    public async Task Refresh_and_logout_without_a_cookie()
    {
        var client = Factory.CreateBrowserClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync(Refresh, null)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync(Logout, null)).StatusCode);
    }

    private static string RefreshCookieValue(HttpResponseMessage response)
    {
        var cookie = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("startti_refresh=", StringComparison.Ordinal));
        return cookie["startti_refresh=".Length..cookie.IndexOf(';', StringComparison.Ordinal)];
    }
}
