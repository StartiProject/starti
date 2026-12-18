using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace StartTI.Api.Tests;

/// <summary>Sobe a API em memória. O banco não é acessado pelos endpoints testados aqui.</summary>
public sealed class StartTIApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", "Host=localhost;Database=startti_tests;Username=test;Password=test");
    }
}
