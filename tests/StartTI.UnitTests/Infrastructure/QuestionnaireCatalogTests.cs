using StartTI.Domain.Diagnostics;
using StartTI.Infrastructure.Content;

namespace StartTI.UnitTests.Infrastructure;

public sealed class QuestionnaireCatalogTests
{
    private const string Valid = """
        version: teste-v1
        estimatedMinutes: 3
        dimensions:
          - { id: logica, name: Lógica, description: Raciocínio }
          - { id: visual, name: Visual, description: Aparência }
        blocks:
          - id: momento
            title: Seu momento
            questions:
              - id: horas
                text: Quantas horas?
                type: choice
                context: Horas por semana
                options:
                  - { id: poucas, text: Poucas }
                  - { id: muitas, text: Muitas }
          - id: afinidades
            title: Afinidades
            questions:
              - { id: logica-1, text: Gosto de lógica., type: scale, weights: { logica: 2 } }
              - id: tarefa
                text: Qual tarefa?
                type: choice
                options:
                  - { id: tela, text: Tela, weights: { visual: 2 } }
                  - { id: codigo, text: Código, weights: { logica: 1 } }
        """;

    [Fact]
    public void Parses_a_valid_file_into_the_domain_model()
    {
        var questionnaire = YamlQuestionnaireCatalog.Parse(Valid, "teste.yaml");

        Assert.Equal("teste-v1", questionnaire.Version);
        Assert.Equal(3, questionnaire.Questions.Count());
        var tarefa = questionnaire.FindQuestion("tarefa")!;
        Assert.Equal(QuestionType.Choice, tarefa.Type);
        Assert.Equal(2, tarefa.Options[0].Weights["visual"]);
        Assert.Equal("Horas por semana", questionnaire.FindQuestion("horas")!.ContextLabel);
    }

    [Fact]
    public void Rejects_an_unknown_property_so_typos_do_not_pass_silently()
    {
        var yaml = Valid.Replace("estimatedMinutes: 3", "estimatedMinutes: 3\nestimatedMinute: 4", StringComparison.Ordinal);

        var error = Assert.Throws<InvalidOperationException>(() => YamlQuestionnaireCatalog.Parse(yaml, "teste.yaml"));
        Assert.Contains("YAML inválido", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Rejects_an_unknown_question_type()
    {
        var yaml = Valid.Replace("type: scale", "type: slider", StringComparison.Ordinal);

        var error = Assert.Throws<InvalidOperationException>(() => YamlQuestionnaireCatalog.Parse(yaml, "teste.yaml"));
        Assert.Contains("slider", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Reports_every_rule_violation_with_the_file_name()
    {
        var yaml = Valid.Replace("weights: { visual: 2 }", "weights: { estetica: 2 }", StringComparison.Ordinal);

        var error = Assert.Throws<InvalidOperationException>(() => YamlQuestionnaireCatalog.Parse(yaml, "teste.yaml"));
        Assert.Contains("teste.yaml", error.Message, StringComparison.Ordinal);
        Assert.Contains("dimensão desconhecida 'estetica'", error.Message, StringComparison.Ordinal);
        Assert.Contains("Nenhuma pergunta pontua na dimensão 'visual'", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Fails_when_the_current_version_does_not_exist()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => YamlQuestionnaireCatalog.Load(RepositoryContent.Diagnostico, "diagnostico-v99"));
        Assert.Contains("diagnostico-v99", error.Message, StringComparison.Ordinal);
    }

    /// <summary>O arquivo real do repositório: o CI quebra se alguém publicar um questionário inválido (US-12).</summary>
    [Fact]
    public void The_questionnaires_in_the_repository_are_valid()
    {
        var catalog = YamlQuestionnaireCatalog.Load(RepositoryContent.Diagnostico, "diagnostico-v1");

        Assert.Equal(15, catalog.Current.Questions.Count());
        Assert.Equal(["logica", "visual", "pessoas", "dados", "qualidade"], catalog.Current.Dimensions.Select(d => d.Id));
        Assert.Same(catalog.Current, catalog.Find("diagnostico-v1"));
    }
}

internal static class RepositoryContent
{
    /// <summary>Sobe a partir da pasta dos testes até achar <c>content/</c> na raiz do repositório.</summary>
    public static string Diagnostico { get; } = Find();

    private static string Find()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "content", "diagnostico");
            if (Directory.Exists(candidate) && File.Exists(Path.Combine(dir.FullName, "VERSION")))
                return candidate;
        }
        throw new InvalidOperationException("Pasta content/diagnostico do repositório não encontrada.");
    }
}
