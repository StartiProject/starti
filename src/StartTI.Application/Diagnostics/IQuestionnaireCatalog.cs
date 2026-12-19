using StartTI.Domain.Diagnostics;

namespace StartTI.Application.Diagnostics;

/// <summary>Questionários curados disponíveis (ADR 0010). Os antigos continuam acessíveis pela versão.</summary>
public interface IQuestionnaireCatalog
{
    Questionnaire Current { get; }

    Questionnaire? Find(string version);
}

public sealed class DiagnosticOptions
{
    public const string SectionName = "Diagnostic";

    /// <summary>Versão em uso para diagnósticos novos.</summary>
    public string CurrentVersion { get; set; } = "";

    /// <summary>Pasta dos arquivos YAML. Relativa à pasta da aplicação, para onde o build copia <c>content/</c>.</summary>
    public string ContentPath { get; set; } = "content/diagnostico";
}
