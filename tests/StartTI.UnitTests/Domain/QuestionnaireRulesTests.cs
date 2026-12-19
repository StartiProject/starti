using StartTI.Domain.Diagnostics;

namespace StartTI.UnitTests.Domain;

public sealed class QuestionnaireRulesTests
{
    private static readonly Dictionary<string, int> NoWeights = [];

    private static Question Scale(string id, string dimension) =>
        new(id, "Frase", QuestionType.Scale, [], new Dictionary<string, int> { [dimension] = 1 }, null);

    private static Questionnaire With(params Question[] questions) =>
        new("v1", 5, [new Dimension("logica", "Lógica", "d")], [new QuestionBlock("b", "Bloco", null, questions)]);

    [Fact]
    public void Accepts_a_minimal_valid_questionnaire()
    {
        Assert.Empty(QuestionnaireRules.Validate(With(Scale("q1", "logica"))));
    }

    [Fact]
    public void Rejects_repeated_question_ids()
    {
        var errors = QuestionnaireRules.Validate(With(Scale("q1", "logica"), Scale("q1", "logica")));
        Assert.Contains(errors, e => e.Contains("pergunta repetido: 'q1'", StringComparison.Ordinal));
    }

    [Fact]
    public void Rejects_a_scored_choice_with_an_option_without_weight()
    {
        var question = new Question("q2", "Qual?", QuestionType.Choice,
            [new QuestionOption("a", "A", new Dictionary<string, int> { ["logica"] = 1 }), new QuestionOption("b", "B", NoWeights)],
            NoWeights, null);

        var errors = QuestionnaireRules.Validate(With(Scale("q1", "logica"), question));
        Assert.Contains(errors, e => e.Contains("toda opção precisa de peso", StringComparison.Ordinal));
    }

    [Fact]
    public void Rejects_a_context_question_that_scores()
    {
        var question = new Question("q2", "Qual?", QuestionType.Choice,
            [new QuestionOption("a", "A", new Dictionary<string, int> { ["logica"] = 1 }), new QuestionOption("b", "B", NoWeights)],
            NoWeights, "Contexto");

        var errors = QuestionnaireRules.Validate(With(Scale("q1", "logica"), question));
        Assert.Contains(errors, e => e.Contains("é de contexto e não pode pontuar", StringComparison.Ordinal));
    }

    [Fact]
    public void Rejects_unknown_dimensions_and_dimensions_no_question_reaches()
    {
        var questionnaire = new Questionnaire("v1", 5,
            [new Dimension("logica", "Lógica", "d"), new Dimension("dados", "Dados", "d")],
            [new QuestionBlock("b", "Bloco", null, [Scale("q1", "estetica")])]);

        var errors = QuestionnaireRules.Validate(questionnaire);
        Assert.Contains(errors, e => e.Contains("dimensão desconhecida 'estetica'", StringComparison.Ordinal));
        Assert.Contains(errors, e => e.Contains("Nenhuma pergunta pontua na dimensão 'dados'", StringComparison.Ordinal));
    }

    [Fact]
    public void Rejects_a_scale_question_with_options()
    {
        var question = new Question("q1", "Frase", QuestionType.Scale,
            [new QuestionOption("a", "A", NoWeights)], new Dictionary<string, int> { ["logica"] = 1 }, null);

        Assert.Contains(QuestionnaireRules.Validate(With(question)),
            e => e.Contains("é de escala e não pode ter opções", StringComparison.Ordinal));
    }
}
