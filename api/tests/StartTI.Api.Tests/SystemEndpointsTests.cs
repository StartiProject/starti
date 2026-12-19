using System.Net;
using System.Net.Http.Json;
using StartTI.Api.Controllers;

namespace StartTI.Api.Tests;

public sealed class SystemEndpointsTests(PostgresFixture database) : IntegrationTest(database)
{
    [Fact]
    public async Task Live_health_check_responds()
    {
        var response = await Factory.CreateClient().GetAsync(new Uri("/health/live", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Ready_health_check_reaches_the_real_database()
    {
        var response = await Factory.CreateClient().GetAsync(new Uri("/health/ready", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("vector", await Scalar<string>("select extname::text from pg_extension where extname = 'vector'"));
    }

    [Fact]
    public async Task System_info_returns_name_version_and_environment()
    {
        var info = await Factory.CreateClient().GetFromJsonAsync<SystemInfoResponse>(new Uri("/api/system/info", UriKind.Relative));

        Assert.NotNull(info);
        Assert.Equal("StartTI", info.Name);
        Assert.Equal("Testing", info.Environment);
    }
}
