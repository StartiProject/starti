using StartTI.Domain.Common;

namespace StartTI.Domain.Diagnostics;

public enum DiagnosticStatus
{
    InProgress,
    Completed,
}

public static class DiagnosticErrors
{
    public static readonly Error AlreadyCompleted =
        new("diagnostic.completed", "Este diagnóstico já foi concluído.", ErrorType.Conflict);

    public static readonly Error NotFound =
        new("diagnostic.not_found", "Diagnóstico não encontrado.", ErrorType.NotFound);

    public static readonly Error ChangedElsewhere = new("diagnostic.changed_elsewhere",
        "Este diagnóstico foi alterado em outra aba. Recarregue para continuar.", ErrorType.Conflict);

    public const string MissingAnswer = "Responda esta pergunta.";
    public const string InvalidAnswer = "Resposta inválida para esta pergunta.";
}

/// <summary>
/// Um diagnóstico de uma pessoa (agregado). Recebe respostas enquanto está em andamento; ao concluir, calcula o perfil
/// e fica somente leitura. Guarda a versão do questionário respondida (ADR 0010).
/// </summary>
public sealed class DiagnosticAttempt : Entity
{
    private Dictionary<string, DiagnosticAnswer> answers = new(StringComparer.Ordinal);

    private DiagnosticAttempt() { }

    private DiagnosticAttempt(Guid userId, string questionnaireVersion, DateTimeOffset now)
    {
        UserId = userId;
        QuestionnaireVersion = questionnaireVersion;
        Status = DiagnosticStatus.InProgress;
        StartedAt = now;
    }

    public Guid UserId { get; private set; }

    public string QuestionnaireVersion { get; private set; } = string.Empty;

    public DiagnosticStatus Status { get; private set; }

    public IReadOnlyDictionary<string, DiagnosticAnswer> Answers => answers;

    public DiagnosticProfile? Profile { get; private set; }

    public DateTimeOffset StartedAt { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    /// <summary>
    /// Versão da linha no banco (o <c>xmin</c> do Postgres, ADR 0011). O cliente devolve a versão que carregou;
    /// se outra aba salvou antes, as versões não batem e o salvamento é recusado.
    /// </summary>
    public uint Version { get; private set; }

    public static DiagnosticAttempt Start(Guid userId, Questionnaire questionnaire, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(questionnaire);
        return new DiagnosticAttempt(userId, questionnaire.Version, now);
    }

    /// <summary>Guarda as respostas de um bloco, somando às anteriores. Nada é salvo se alguma for inválida.</summary>
    public Result SaveAnswers(Questionnaire questionnaire, IReadOnlyDictionary<string, DiagnosticAnswer> newAnswers)
    {
        EnsureSameVersion(questionnaire);
        ArgumentNullException.ThrowIfNull(newAnswers);
        if (Status == DiagnosticStatus.Completed)
            return DiagnosticErrors.AlreadyCompleted;

        var invalid = newAnswers
            .Where(a => questionnaire.FindQuestion(a.Key) is not { } q || !q.IsValidAnswer(a.Value))
            .ToDictionary(a => a.Key, _ => new[] { DiagnosticErrors.InvalidAnswer }, StringComparer.Ordinal);
        if (invalid.Count > 0)
            return Error.Validation(invalid);

        // Reatribui o dicionário: o EF detecta a mudança na coluna jsonb pela referência.
        answers = new Dictionary<string, DiagnosticAnswer>(answers, StringComparer.Ordinal);
        foreach (var (questionId, answer) in newAnswers)
            answers[questionId] = answer;
        return Result.Success();
    }

    /// <summary>Conclui se todas as perguntas foram respondidas; calcula e grava o perfil.</summary>
    public Result Complete(Questionnaire questionnaire, DateTimeOffset now)
    {
        EnsureSameVersion(questionnaire);
        if (Status == DiagnosticStatus.Completed)
            return DiagnosticErrors.AlreadyCompleted;

        var missing = questionnaire.Questions
            .Where(q => !answers.ContainsKey(q.Id))
            .ToDictionary(q => q.Id, _ => new[] { DiagnosticErrors.MissingAnswer }, StringComparer.Ordinal);
        if (missing.Count > 0)
            return Error.Validation(missing) with { Code = "diagnostic.incomplete", Message = "Faltam respostas." };

        Profile = ProfileCalculator.Calculate(questionnaire, answers);
        Status = DiagnosticStatus.Completed;
        CompletedAt = now;
        return Result.Success();
    }

    private void EnsureSameVersion(Questionnaire questionnaire)
    {
        ArgumentNullException.ThrowIfNull(questionnaire);
        if (questionnaire.Version != QuestionnaireVersion)
            throw new InvalidOperationException(
                $"Diagnóstico da versão '{QuestionnaireVersion}' recebeu o questionário '{questionnaire.Version}'.");
    }
}
