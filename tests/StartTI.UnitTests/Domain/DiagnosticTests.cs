using StartTI.Domain.Common;
using StartTI.Domain.Diagnostics;

namespace StartTI.UnitTests.Domain;

public sealed class DiagnosticTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 19, 12, 0, 0, TimeSpan.Zero);
    private static readonly Dictionary<string, int> None = [];

    /// <summary>
    /// Questionário pequeno com conta fácil: lógica vale no máximo 2 (escala) + 2 (escolha) = 4;
    /// visual vale no máximo 2 (escolha).
    /// </summary>
    private static readonly Questionnaire Q = new("teste-v1", 3,
        [new Dimension("logica", "Lógica", "d"), new Dimension("visual", "Visual", "d")],
        [
            new QuestionBlock("momento", "Momento", null,
            [
                new Question("horas", "Horas?", QuestionType.Choice,
                    [new QuestionOption("poucas", "Até 3 horas", None), new QuestionOption("muitas", "15 ou mais", None)],
                    None, "Horas por semana"),
            ]),
            new QuestionBlock("afinidades", "Afinidades", null,
            [
                new Question("logica-1", "Gosto de lógica.", QuestionType.Scale, [], new Dictionary<string, int> { ["logica"] = 2 }, null),
                new Question("tarefa", "Qual?", QuestionType.Choice,
                [
                    new QuestionOption("codigo", "Código", new Dictionary<string, int> { ["logica"] = 2 }),
                    new QuestionOption("tela", "Tela", new Dictionary<string, int> { ["visual"] = 2 }),
                ], None, null),
            ]),
        ]);

    private static Dictionary<string, DiagnosticAnswer> All(int scale, string tarefa) => new()
    {
        ["horas"] = DiagnosticAnswer.Choice("muitas"),
        ["logica-1"] = DiagnosticAnswer.OnScale(scale),
        ["tarefa"] = DiagnosticAnswer.Choice(tarefa),
    };

    [Theory]
    [InlineData(5, "codigo", 100, 0)]
    [InlineData(1, "codigo", 50, 0)]
    [InlineData(3, "tela", 25, 100)]
    [InlineData(1, "tela", 0, 100)]
    public void Profile_scores_each_dimension_from_0_to_100(int scale, string tarefa, int logica, int visual)
    {
        var profile = ProfileCalculator.Calculate(Q, All(scale, tarefa));

        Assert.Equal(logica, profile.Scores["logica"]);
        Assert.Equal(visual, profile.Scores["visual"]);
    }

    [Fact]
    public void Profile_keeps_context_answers_as_text_and_does_not_score_them()
    {
        var profile = ProfileCalculator.Calculate(Q, All(5, "codigo"));

        Assert.Equal([new ProfileContextItem("Horas por semana", "15 ou mais")], profile.Context);
    }

    [Fact]
    public void Saving_merges_answers_block_by_block()
    {
        var attempt = DiagnosticAttempt.Start(Guid.NewGuid(), Q, Now);

        Assert.True(attempt.SaveAnswers(Q, new Dictionary<string, DiagnosticAnswer> { ["horas"] = DiagnosticAnswer.Choice("poucas") }).IsSuccess);
        Assert.True(attempt.SaveAnswers(Q, new Dictionary<string, DiagnosticAnswer> { ["logica-1"] = DiagnosticAnswer.OnScale(4) }).IsSuccess);
        Assert.True(attempt.SaveAnswers(Q, new Dictionary<string, DiagnosticAnswer> { ["horas"] = DiagnosticAnswer.Choice("muitas") }).IsSuccess);

        Assert.Equal(2, attempt.Answers.Count);
        Assert.Equal("muitas", attempt.Answers["horas"].OptionId);
        Assert.Equal(DiagnosticStatus.InProgress, attempt.Status);
    }

    [Theory]
    [InlineData("logica-1", null, 6)]
    [InlineData("logica-1", "codigo", null)]
    [InlineData("tarefa", "inexistente", null)]
    [InlineData("pergunta-que-nao-existe", "codigo", null)]
    public void Saving_rejects_invalid_answers_without_keeping_any(string questionId, string? optionId, int? scale)
    {
        var attempt = DiagnosticAttempt.Start(Guid.NewGuid(), Q, Now);

        var result = attempt.SaveAnswers(Q, new Dictionary<string, DiagnosticAnswer>
        {
            ["horas"] = DiagnosticAnswer.Choice("poucas"),
            [questionId] = new DiagnosticAnswer(optionId, scale),
        });

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Equal([questionId], result.Error.Fields.Keys);
        Assert.Empty(attempt.Answers);
    }

    [Fact]
    public void Completing_requires_every_question()
    {
        var attempt = DiagnosticAttempt.Start(Guid.NewGuid(), Q, Now);
        attempt.SaveAnswers(Q, new Dictionary<string, DiagnosticAnswer> { ["horas"] = DiagnosticAnswer.Choice("poucas") });

        var result = attempt.Complete(Q, Now);

        Assert.False(result.IsSuccess);
        Assert.Equal("diagnostic.incomplete", result.Error.Code);
        Assert.Equal(["logica-1", "tarefa"], result.Error.Fields.Keys.Order());
        Assert.Null(attempt.Profile);
    }

    [Fact]
    public void Completing_stores_the_profile_and_locks_the_attempt()
    {
        var attempt = DiagnosticAttempt.Start(Guid.NewGuid(), Q, Now);
        attempt.SaveAnswers(Q, All(5, "codigo"));

        Assert.True(attempt.Complete(Q, Now.AddMinutes(4)).IsSuccess);

        Assert.Equal(DiagnosticStatus.Completed, attempt.Status);
        Assert.Equal(Now.AddMinutes(4), attempt.CompletedAt);
        Assert.Equal(100, attempt.Profile!.Scores["logica"]);
        Assert.Equal(DiagnosticErrors.AlreadyCompleted, attempt.SaveAnswers(Q, All(1, "tela")).Error);
        Assert.Equal(DiagnosticErrors.AlreadyCompleted, attempt.Complete(Q, Now).Error);
    }

    [Fact]
    public void An_attempt_only_accepts_the_questionnaire_version_it_started_with()
    {
        var attempt = DiagnosticAttempt.Start(Guid.NewGuid(), Q, Now);

        Assert.Throws<InvalidOperationException>(() => attempt.Complete(Q with { Version = "teste-v2" }, Now));
    }
}
