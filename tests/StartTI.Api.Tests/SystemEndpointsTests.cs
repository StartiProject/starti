using System.Net;
using System.Net.Http.Json;
using StartTI.Api.Controllers;

namespace StartTI.Api.Tests;

public sealed class SystemEndpointsTests(StartTIApiFactory factory) : IClassFixture<StartTIApiFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task Live_health_check_responds_without_touching_the_database()
    {
        var response = await client.GetAsync(new Uri("/health/live", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task System_info_returns_name_version_and_environment()
    {
        var info = await client.GetFromJsonAsync<SystemInfoResponse>(new Uri("/api/system/info", UriKind.Relative));

        Assert.NotNull(info);
        Assert.Equal("StartTI", info.Name);
        Assert.Equal("0.1.0", info.Version);
        Assert.Equal("Testing", info.Environment);
    }
}
