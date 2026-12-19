using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StartTI.Application;
using StartTI.Application.Messaging;
using StartTI.Domain.Common;

namespace StartTI.UnitTests.Application;

public sealed class PipelineTests
{
    [Fact]
    public async Task Invalid_request_returns_validation_error_without_reaching_the_handler()
    {
        using var provider = BuildProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.Send(new Echo(""));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal(["Texto obrigatório."], result.Error.Fields["text"]);
        Assert.Equal(0, EchoHandler.Calls);
    }

    [Fact]
    public async Task Valid_request_reaches_the_handler()
    {
        using var provider = BuildProvider();
        var sender = provider.GetRequiredService<ISender>();

        var result = await sender.Send(new Echo("olá"));

        Assert.True(result.IsSuccess);
        Assert.Equal("olá", result.Value);
    }

    private static ServiceProvider BuildProvider()
    {
        EchoHandler.Calls = 0;
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Terms:CurrentVersion"] = "2026-12" })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication(configuration);
        services.AddScoped<IRequestHandler<Echo, Result<string>>, EchoHandler>();
        services.AddScoped<IValidator<Echo>, EchoValidator>();
        return services.BuildServiceProvider();
    }

    public sealed record Echo(string Text) : IRequest<Result<string>>;

    public sealed class EchoValidator : AbstractValidator<Echo>
    {
        public EchoValidator() => RuleFor(x => x.Text).NotEmpty().WithMessage("Texto obrigatório.");
    }

    public sealed class EchoHandler : IRequestHandler<Echo, Result<string>>
    {
        public static int Calls { get; set; }

        public Task<Result<string>> Handle(Echo request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult<Result<string>>(request.Text);
        }
    }
}
