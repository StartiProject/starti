using Microsoft.Extensions.Hosting;
using StartTI.Application.Diagnostics;

namespace StartTI.Infrastructure.Content;

/// <summary>Carrega o conteúdo curado ao subir a API: arquivo inválido derruba a inicialização, não a primeira requisição.</summary>
internal sealed class ContentWarmup(IQuestionnaireCatalog catalog) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        _ = catalog.Current;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
