using Microsoft.Extensions.DependencyInjection;

namespace StartTI.Application;

public static class DependencyInjection
{
    /// <summary>Registra os casos de uso. MediatR e validação entram no Marco 1.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services) => services;
}
