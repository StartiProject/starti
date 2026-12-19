using Serilog.Events;
using Serilog.Parsing;
using StartTI.Api.Logging;

namespace StartTI.Api.Tests;

public sealed class SensitiveDataEnricherTests
{
    [Fact]
    public void Removes_secrets_and_masks_emails_including_inside_objects()
    {
        var logEvent = new LogEvent(DateTimeOffset.UtcNow, LogEventLevel.Information, null, new MessageTemplateParser().Parse("x"),
        [
            new LogEventProperty("Password", new ScalarValue("senha123")),
            new LogEventProperty("Email", new ScalarValue("ana@example.com")),
            new LogEventProperty("Request", new StructureValue(
            [
                new LogEventProperty("Email", new ScalarValue("ana@example.com")),
                new LogEventProperty("RefreshToken", new ScalarValue("abc")),
                new LogEventProperty("Name", new ScalarValue("Ana")),
            ])),
        ]);

        new SensitiveDataEnricher().Enrich(logEvent, null!);

        Assert.False(logEvent.Properties.ContainsKey("Password"));
        Assert.Equal("a***@example.com", ((ScalarValue)logEvent.Properties["Email"]).Value);
        var request = (StructureValue)logEvent.Properties["Request"];
        Assert.DoesNotContain(request.Properties, p => p.Name == "RefreshToken");
        Assert.Equal("a***@example.com", ((ScalarValue)request.Properties.Single(p => p.Name == "Email").Value).Value);
        Assert.Equal("Ana", ((ScalarValue)request.Properties.Single(p => p.Name == "Name").Value).Value);
    }
}
