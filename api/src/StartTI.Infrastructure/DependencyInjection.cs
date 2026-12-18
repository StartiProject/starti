using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StartTI.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Serviços externos (JWT, hash de senha, camada de IA). Começam a ser preenchidos no Marco 1.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return services;
    }
}
