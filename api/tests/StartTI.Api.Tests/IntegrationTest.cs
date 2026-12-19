using System.Net.Http.Headers;
using System.Net.Http.Json;
using Npgsql;
using StartTI.Api.Controllers;

namespace StartTI.Api.Tests;

[Collection(IntegrationTestGroup.Name)]
public abstract class IntegrationTest(PostgresFixture database) : IAsyncLifetime
{
    protected const string TermsVersion = "2027-01";
    protected const string ValidPassword = "startti2026";

    private StartTIApiFactory? factory;

    protected PostgresFixture Database { get; } = database;

    protected StartTIApiFactory Factory => factory ??= CreateFactory();

    protected virtual StartTIApiFactory CreateFactory() => new(Database.ConnectionString);

    public async Task InitializeAsync()
    {
        _ = Factory.Server; // aplica as migrations antes de limpar
        await Database.ResetAsync();
    }

    public async Task DisposeAsync()
    {
        if (factory is not null)
            await factory.DisposeAsync();
    }

    protected static object RegisterBody(string email = "ana@example.com", string password = ValidPassword, string name = "Ana Silva") =>
        new { name, email, password, isAdult = true, acceptedTermsVersion = TermsVersion };

    protected static async Task<AuthResponse> ReadAuth(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<AuthResponse>())!;

    protected static void UseBearer(HttpClient client, string accessToken) =>
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

    protected async Task<T> Scalar<T>(string sql)
    {
        await using var connection = new NpgsqlConnection(Database.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        return (T)(await command.ExecuteScalarAsync())!;
    }
}
