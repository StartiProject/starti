using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using StartTI.Api.Controllers;
using StartTI.Application.Diagnostics;
using StartTI.Domain.Diagnostics;

namespace StartTI.Api.Tests;

/// <summary>US-14: a consulta documentada em docs/metricas devolve a taxa certa sobre dados conhecidos.</summary>
public sealed class MetricsTests(PostgresFixture database) : IntegrationTest(database)
{
    [Fact]
    public async Task Completion_rate_query_counts_started_and_completed_diagnostics()
    {
        var questionnaire = Factory.Services.GetRequiredService<IQuestionnaireCatalog>().Current;
        var everything = questionnaire.Questions.ToDictionary(q => q.Id,
            q => q.Type == QuestionType.Scale ? new AnswerDto(null, 3) : new AnswerDto(q.Options[0].Id, null));

        foreach (var (email, completes) in new[] { ("a@example.com", true), ("b@example.com", true), ("c@example.com", false) })
        {
            using var client = Factory.CreateBrowserClient();
            UseBearer(client, (await ReadAuth(await client.PostAsJsonAsync("/api/auth/register", RegisterBody(email)))).AccessToken);
            var diagnostic = (await (await client.PostAsync("/api/diagnostic/attempts", null)).Content.ReadFromJsonAsync<DiagnosticResponse>())!;
            if (!completes)
                continue;

            var saved = (await (await client.PutAsJsonAsync($"/api/diagnostic/attempts/{diagnostic.Id}/answers",
                new SaveAnswersRequest(diagnostic.Version, everything))).Content.ReadFromJsonAsync<DiagnosticResponse>())!;
            await client.PostAsJsonAsync($"/api/diagnostic/attempts/{diagnostic.Id}/complete", new CompleteRequest(saved.Version));
        }

        await using var connection = new NpgsqlConnection(Database.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(await File.ReadAllTextAsync(RepositoryFile("docs/metricas/conclusao-diagnostico.sql")), connection);
        await using var reader = await command.ExecuteReaderAsync();

        Assert.True(await reader.ReadAsync());
        Assert.Equal("diagnostico-v1", reader.GetString(reader.GetOrdinal("versao")));
        Assert.Equal(3L, reader.GetInt64(reader.GetOrdinal("comecaram")));
        Assert.Equal(2L, reader.GetInt64(reader.GetOrdinal("concluiram")));
        Assert.Equal(66.7m, reader.GetDecimal(reader.GetOrdinal("taxa_conclusao")));
        Assert.False(await reader.ReadAsync());
    }

    private static string RepositoryFile(string relativePath)
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, relativePath);
            if (File.Exists(candidate) && File.Exists(Path.Combine(dir.FullName, "VERSION")))
                return candidate;
        }
        throw new FileNotFoundException(relativePath);
    }
}
