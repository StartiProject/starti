using System.Net;
using System.Net.Http.Json;
using StartTI.Api.Controllers;

namespace StartTI.Api.Tests;

/// <summary>US-13: quem aceitou uma versão antiga dos termos precisa aceitar a nova.</summary>
public sealed class TermsUpdateTests(PostgresFixture database) : IntegrationTest(database)
{
    /// <summary>Cria a conta e volta o aceite para a versão anterior, como uma conta da Sprint 1.</summary>
    private async Task<HttpClient> AccountFromPreviousTerms()
    {
        var client = Factory.CreateBrowserClient();
        var auth = await ReadAuth(await client.PostAsJsonAsync("/api/auth/register", RegisterBody()));
        await Scalar<int>("update consents set terms_version = '2026-12' returning 1");
        await Scalar<int>("update audit_events set details = '{\"termsVersion\": \"2026-12\"}' where type = 'terms_accepted' returning 1");
        UseBearer(client, auth.AccessToken);
        return client;
    }

    [Fact]
    public async Task New_accounts_already_accept_the_current_version()
    {
        using var client = Factory.CreateBrowserClient();
        var auth = await ReadAuth(await client.PostAsJsonAsync("/api/auth/register", RegisterBody()));

        Assert.Null(auth.User.PendingTermsVersion);
        Assert.Equal("2027-01", await Scalar<string>("select terms_version from consents"));
    }

    [Fact]
    public async Task An_account_on_old_terms_sees_the_pending_version_on_me_and_on_login()
    {
        using var client = await AccountFromPreviousTerms();

        var me = await client.GetFromJsonAsync<UserResponse>("/api/me");
        var login = await ReadAuth(await client.PostAsJsonAsync("/api/auth/login", new { email = "ana@example.com", password = ValidPassword }));

        Assert.Equal("2027-01", me!.PendingTermsVersion);
        Assert.Equal("2027-01", login.User.PendingTermsVersion);
    }

    [Fact]
    public async Task Accepting_records_the_consent_and_clears_the_pending_version()
    {
        using var client = await AccountFromPreviousTerms();

        var response = await client.PostAsJsonAsync("/api/me/consents", new { termsVersion = "2027-01" });
        var again = await client.PostAsJsonAsync("/api/me/consents", new { termsVersion = "2027-01" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Null((await response.Content.ReadFromJsonAsync<UserResponse>())!.PendingTermsVersion);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(["2026-12", "2027-01"], await Versions());
        Assert.Equal(1L, await Scalar<long>(
            "select count(*) from audit_events where type = 'terms_accepted' and details->>'termsVersion' = '2027-01'"));
    }

    [Fact]
    public async Task Accepting_an_old_version_is_rejected()
    {
        using var client = await AccountFromPreviousTerms();

        var response = await client.PostAsJsonAsync("/api/me/consents", new { termsVersion = "2026-12" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["2026-12"], await Versions());
    }

    private async Task<string[]> Versions() =>
        (await Scalar<string>("select string_agg(terms_version, ',' order by accepted_at) from consents")).Split(',');
}
