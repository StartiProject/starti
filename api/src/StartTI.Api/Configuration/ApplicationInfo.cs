using System.Reflection;
using StartTI.Application.Abstractions;

namespace StartTI.Api.Configuration;

internal sealed class ApplicationInfo(IHostEnvironment environment) : IApplicationInfo
{
    public string Name => "StartTI";

    public string Version { get; } =
        typeof(ApplicationInfo).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            .Split('+')[0] ?? "0.0.0";

    public string Environment => environment.EnvironmentName;
}
