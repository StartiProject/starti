using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StartTI.Application.Abstractions;
using StartTI.Application.Diagnostics;
using StartTI.Infrastructure.Auth;
using StartTI.Infrastructure.Content;

namespace StartTI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => Encoding.UTF8.GetByteCount(o.SigningKey) >= JwtOptions.MinSigningKeyBytes,
                $"Jwt:SigningKey precisa ter pelo menos {JwtOptions.MinSigningKeyBytes} bytes. Configure por variável de ambiente ou user-secrets.")
            .Validate(o => o.AccessTokenMinutes > 0 && o.RefreshTokenDays > 0, "Durações do JWT precisam ser positivas.")
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IAccessTokenService, JwtAccessTokenService>();
        services.AddSingleton<IPasswordHasher, PasswordHasherAdapter>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();

        services.AddOptions<DiagnosticOptions>()
            .Bind(configuration.GetSection(DiagnosticOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.CurrentVersion), "Diagnostic:CurrentVersion é obrigatório.")
            .ValidateOnStart();
        services.AddSingleton<IQuestionnaireCatalog>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<DiagnosticOptions>>().Value;
            var directory = Path.IsPathRooted(options.ContentPath)
                ? options.ContentPath
                : Path.Combine(AppContext.BaseDirectory, options.ContentPath);
            return YamlQuestionnaireCatalog.Load(directory, options.CurrentVersion);
        });
        services.AddHostedService<ContentWarmup>();

        return services;
    }
}
