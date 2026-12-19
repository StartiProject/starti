using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StartTI.Api.Http;
using StartTI.Application.Diagnostics;
using StartTI.Application.Messaging;
using StartTI.Domain.Diagnostics;

namespace StartTI.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/diagnostic")]
public sealed class DiagnosticController(ISender sender) : ControllerBase
{
    [HttpGet("questionnaire")]
    [ProducesResponseType<QuestionnaireResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<QuestionnaireResponse>> Questionnaire(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetQuestionnaire(), cancellationToken);
        return QuestionnaireResponse.From(result.Value!);
    }

    /// <summary>Começa um diagnóstico (201) ou devolve o que já está em andamento (200).</summary>
    [HttpPost("attempts")]
    [ProducesResponseType<DiagnosticResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<DiagnosticResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DiagnosticResponse>> Start(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new StartDiagnostic(User.Id()), cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        var body = DiagnosticResponse.From(result.Value.Diagnostic);
        return result.Value.Created ? Created("/api/diagnostic/attempts/current", body) : body;
    }

    [HttpGet("attempts/current")]
    [ProducesResponseType<DiagnosticResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DiagnosticResponse>> Current(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCurrentDiagnostic(User.Id()), cancellationToken);
        return result.IsSuccess ? DiagnosticResponse.From(result.Value) : this.ToProblem(result.Error);
    }

    [HttpPut("attempts/{id:guid}/answers")]
    [ProducesResponseType<DiagnosticResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DiagnosticResponse>> SaveAnswers(Guid id, SaveAnswersRequest request, CancellationToken cancellationToken)
    {
        var answers = (request.Answers ?? new Dictionary<string, AnswerDto>()).ToDictionary(a => a.Key, a => new DiagnosticAnswer(a.Value.OptionId, a.Value.Scale));
        var result = await sender.Send(new SaveDiagnosticAnswers(User.Id(), id, request.Version, answers), cancellationToken);
        return result.IsSuccess ? DiagnosticResponse.From(result.Value) : this.ToProblem(result.Error);
    }

    [HttpPost("attempts/{id:guid}/complete")]
    [ProducesResponseType<ProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProfileResponse>> Complete(Guid id, CompleteRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CompleteDiagnostic(User.Id(), id, request.Version), cancellationToken);
        return result.IsSuccess ? ProfileResponse.From(result.Value) : this.ToProblem(result.Error);
    }
}

[ApiController]
[Authorize]
[Route("api/profile")]
public sealed class ProfileController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<ProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileResponse>> Get(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProfile(User.Id()), cancellationToken);
        return result.IsSuccess ? ProfileResponse.From(result.Value) : this.ToProblem(result.Error);
    }
}

/// <summary>Resposta a uma pergunta: <c>optionId</c> para escolha, <c>scale</c> (1 a 5) para escala.</summary>
public sealed record AnswerDto(string? OptionId, int? Scale);

public sealed record SaveAnswersRequest(uint Version, IReadOnlyDictionary<string, AnswerDto>? Answers);

public sealed record CompleteRequest(uint Version);

public sealed record DiagnosticResponse(Guid Id, string QuestionnaireVersion, IReadOnlyDictionary<string, AnswerDto> Answers, uint Version, DateTimeOffset StartedAt)
{
    public static DiagnosticResponse From(DiagnosticView view) => new(
        view.Id, view.QuestionnaireVersion,
        view.Answers.ToDictionary(a => a.Key, a => new AnswerDto(a.Value.OptionId, a.Value.Scale)),
        view.Version, view.StartedAt);
}

public sealed record OptionResponse(string Id, string Text);

public sealed record QuestionResponse(string Id, string Text, string Type, IReadOnlyList<OptionResponse> Options);

public sealed record BlockResponse(string Id, string Title, string? Description, IReadOnlyList<QuestionResponse> Questions);

/// <summary>Questionário para o front, sem os pesos: eles ficam só na API.</summary>
public sealed record QuestionnaireResponse(string Version, int EstimatedMinutes, int QuestionCount, IReadOnlyList<BlockResponse> Blocks)
{
    public static QuestionnaireResponse From(Questionnaire q) => new(
        q.Version, q.EstimatedMinutes, q.Questions.Count(),
        [.. q.Blocks.Select(b => new BlockResponse(b.Id, b.Title, b.Description, [.. b.Questions.Select(x => new QuestionResponse(
            x.Id, x.Text, x.Type == QuestionType.Scale ? "scale" : "choice",
            [.. x.Options.Select(o => new OptionResponse(o.Id, o.Text))]))]))]);
}

public sealed record DimensionScoreResponse(string Id, string Name, string Description, int Score);

public sealed record ContextItemResponse(string Label, string Value);

public sealed record ProfileResponse(
    Guid DiagnosticId,
    string QuestionnaireVersion,
    DateTimeOffset CompletedAt,
    IReadOnlyList<DimensionScoreResponse> Scores,
    IReadOnlyList<string> Strongest,
    IReadOnlyList<ContextItemResponse> Context)
{
    public static ProfileResponse From(ProfileView view) => new(
        view.DiagnosticId, view.QuestionnaireVersion, view.CompletedAt,
        [.. view.Scores.Select(s => new DimensionScoreResponse(s.Id, s.Name, s.Description, s.Score))],
        view.Strongest,
        [.. view.Context.Select(c => new ContextItemResponse(c.Label, c.Value))]);
}
