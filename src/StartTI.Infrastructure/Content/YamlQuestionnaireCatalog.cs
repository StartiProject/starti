using System.Globalization;
using StartTI.Application.Diagnostics;
using StartTI.Domain.Diagnostics;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace StartTI.Infrastructure.Content;

/// <summary>
/// Lê os questionários de <c>content/diagnostico/*.yaml</c>, valida com <see cref="QuestionnaireRules"/> e guarda em
/// memória. Qualquer erro impede a API de subir, com a lista de problemas por arquivo.
/// </summary>
internal sealed class YamlQuestionnaireCatalog : IQuestionnaireCatalog
{
    private readonly Dictionary<string, Questionnaire> _byVersion;

    private YamlQuestionnaireCatalog(Dictionary<string, Questionnaire> byVersion, string currentVersion)
    {
        _byVersion = byVersion;
        Current = byVersion.TryGetValue(currentVersion, out var current)
            ? current
            : throw new InvalidOperationException(
                $"Diagnostic:CurrentVersion '{currentVersion}' não existe. Disponíveis: {string.Join(", ", byVersion.Keys)}.");
    }

    public Questionnaire Current { get; }

    public Questionnaire? Find(string version) => _byVersion.GetValueOrDefault(version);

    public static YamlQuestionnaireCatalog Load(string directory, string currentVersion)
    {
        if (!Directory.Exists(directory))
            throw new InvalidOperationException($"Pasta de questionários não encontrada: {directory}");

        var byVersion = new Dictionary<string, Questionnaire>(StringComparer.Ordinal);
        foreach (var file in Directory.EnumerateFiles(directory, "*.yaml").Order(StringComparer.Ordinal))
        {
            var questionnaire = Parse(File.ReadAllText(file), Path.GetFileName(file));
            if (!byVersion.TryAdd(questionnaire.Version, questionnaire))
                throw new InvalidOperationException($"Versão '{questionnaire.Version}' repetida em {Path.GetFileName(file)}.");
        }

        return new YamlQuestionnaireCatalog(byVersion, currentVersion);
    }

    public static Questionnaire Parse(string yaml, string source)
    {
        QuestionnaireFile file;
        try
        {
            file = Deserializer.Deserialize<QuestionnaireFile>(yaml)
                ?? throw new InvalidOperationException($"{source}: arquivo vazio.");
        }
        catch (YamlException e)
        {
            throw new InvalidOperationException($"{source}: YAML inválido na linha {e.Start.Line}: {e.Message}", e);
        }

        var questionnaire = file.ToDomain(source);
        var errors = QuestionnaireRules.Validate(questionnaire);
        if (errors.Count > 0)
            throw new InvalidOperationException($"{source} tem {errors.Count} erro(s):{Environment.NewLine}- " +
                string.Join(Environment.NewLine + "- ", errors));

        return questionnaire;
    }

    // Propriedade desconhecida é erro: um erro de digitação no YAML não pode passar em silêncio.
    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    // Modelos de leitura do YAML: mutáveis por exigência do YamlDotNet, convertidos logo para o domínio.
#pragma warning disable CA1812, CA2227, CA1002 // instanciados por reflexão; listas mutáveis exigidas pelo desserializador
    private sealed class QuestionnaireFile
    {
        public string? Version { get; set; }
        public int EstimatedMinutes { get; set; }
        public List<DimensionFile> Dimensions { get; set; } = [];
        public List<BlockFile> Blocks { get; set; } = [];

        public Questionnaire ToDomain(string source) => new(
            Version ?? throw new InvalidOperationException($"{source}: falta 'version'."),
            EstimatedMinutes,
            [.. Dimensions.Select(d => new Dimension(d.Id ?? "", d.Name ?? "", d.Description ?? ""))],
            [.. Blocks.Select(b => b.ToDomain(source))]);
    }

    private sealed class DimensionFile
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    private sealed class BlockFile
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public List<QuestionFile> Questions { get; set; } = [];

        public QuestionBlock ToDomain(string source) =>
            new(Id ?? "", Title ?? "", Description, [.. Questions.Select(q => q.ToDomain(source))]);
    }

    private sealed class QuestionFile
    {
        public string? Id { get; set; }
        public string? Text { get; set; }
        public string? Type { get; set; }
        public string? Context { get; set; }
        public Dictionary<string, int> Weights { get; set; } = [];
        public List<OptionFile> Options { get; set; } = [];

        public Question ToDomain(string source)
        {
            var type = Type?.ToLower(CultureInfo.InvariantCulture) switch
            {
                "choice" => QuestionType.Choice,
                "scale" => QuestionType.Scale,
                _ => throw new InvalidOperationException($"{source}: pergunta '{Id}' com tipo '{Type}' (use choice ou scale)."),
            };
            return new Question(Id ?? "", Text ?? "", type,
                [.. Options.Select(o => new QuestionOption(o.Id ?? "", o.Text ?? "", o.Weights))], Weights, Context);
        }
    }

    private sealed class OptionFile
    {
        public string? Id { get; set; }
        public string? Text { get; set; }
        public Dictionary<string, int> Weights { get; set; } = [];
    }
#pragma warning restore CA1812, CA2227, CA1002
}
