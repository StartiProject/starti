using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StartTI.Api.Http;
using StartTI.Application.Messaging;
using StartTI.Application.Users;

namespace StartTI.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/me")]
public sealed class MeController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponse>> Get(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCurrentUser(User.Id()), cancellationToken);
        return result.IsSuccess ? UserResponse.From(result.Value) : this.ToProblem(result.Error);
    }

    /// <summary>Aceita a versão atual dos termos (US-13).</summary>
    [HttpPost("consents")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserResponse>> AcceptTerms(AcceptTermsRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AcceptTerms(User.Id(), request.TermsVersion ?? string.Empty), cancellationToken);
        return result.IsSuccess ? UserResponse.From(result.Value) : this.ToProblem(result.Error);
    }
}

public sealed record AcceptTermsRequest(string? TermsVersion);
