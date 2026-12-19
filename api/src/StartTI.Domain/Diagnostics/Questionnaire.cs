namespace StartTI.Domain.Diagnostics;

/// <summary>Tipo de pergunta. <see cref="Scale"/> vai de 1 (discordo) a 5 (concordo).</summary>
public enum QuestionType
{
    Choice,
    Scale,
}

/// <summary>Uma dimensão de afinidade do perfil (lógica, visual, pessoas, dados, qualidade).</summary>
public sealed record Dimension(string Id, string Name, string Description);

/// <summary>
/// Opção de uma pergunta de escolha. Sem pesos, a opção é só contexto (ex.: horas por semana) e não pontua.
/// </summary>
public sealed record QuestionOption(string Id, string Text, IReadOnlyDictionary<string, int> Weights);

/// <summary>
/// Pergunta do diagnóstico. Em <see cref="QuestionType.Scale"/>, <see cref="Weights"/> multiplica a resposta;
/// em <see cref="QuestionType.Choice"/>, os pesos ficam em cada opção. <see cref="ContextLabel"/> marca as perguntas
/// de contexto que aparecem no perfil.
/// </summary>
public sealed record Question(
    string Id,
    string Text,
    QuestionType Type,
    IReadOnlyList<QuestionOption> Options,
    IReadOnlyDictionary<string, int> Weights,
    string? ContextLabel)
{
    public const int ScaleMin = 1;
    public const int ScaleMax = 5;

    public bool IsValidAnswer(DiagnosticAnswer answer) => Type switch
    {
        QuestionType.Scale => answer.Scale is >= ScaleMin and <= ScaleMax && answer.OptionId is null,
        QuestionType.Choice => answer.Scale is null && Options.Any(o => o.Id == answer.OptionId),
        _ => false,
    };
}

public sealed record QuestionBlock(string Id, string Title, string? Description, IReadOnlyList<Question> Questions);

/// <summary>
/// Questionário curado (ADR 0010). Imutável depois de publicado: mudança de conteúdo vira versão nova.
/// </summary>
public sealed record Questionnaire(
    string Version,
    int EstimatedMinutes,
    IReadOnlyList<Dimension> Dimensions,
    IReadOnlyList<QuestionBlock> Blocks)
{
    public IEnumerable<Question> Questions => Blocks.SelectMany(b => b.Questions);

    public Question? FindQuestion(string id) => Questions.FirstOrDefault(q => q.Id == id);
}

/// <summary>Resposta a uma pergunta: o id da opção (escolha) ou o valor de 1 a 5 (escala).</summary>
public sealed record DiagnosticAnswer(string? OptionId, int? Scale)
{
    public static DiagnosticAnswer Choice(string optionId) => new(optionId, null);

    public static DiagnosticAnswer OnScale(int value) => new(null, value);
}
