namespace StartTI.Application.Abstractions;

/// <summary>Informações públicas da aplicação, expostas para o front e para monitoramento.</summary>
public interface IApplicationInfo
{
    string Name { get; }

    string Version { get; }

    string Environment { get; }
}
