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
        if (!Guid.TryParse(User.FindFirst("sub")?.Value, out var userId))
            return Unauthorized();

        var result = await sender.Send(new GetCurrentUser(userId), cancellationToken);
        return result.IsSuccess ? UserResponse.From(result.Value) : this.ToProblem(result.Error);
    }
}
