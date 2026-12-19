using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StartTI.Api.Auth;
using StartTI.Api.Http;
using StartTI.Application.Auth;
using StartTI.Application.Messaging;

namespace StartTI.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Cria a conta, registra o aceite dos termos e já inicia a sessão.</summary>
    [HttpPost("register")]
    [EnableRateLimiting(AuthConfiguration.LoginRateLimitPolicy)]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(request.ToCommand(), cancellationToken);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, StartSession(result.Value))
            : this.ToProblem(result.Error);
    }

    [HttpPost("login")]
    [EnableRateLimiting(AuthConfiguration.LoginRateLimitPolicy)]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginUser(request.Email ?? string.Empty, request.Password ?? string.Empty), cancellationToken);
        return result.IsSuccess ? StartSession(result.Value) : this.ToProblem(result.Error);
    }

    /// <summary>Troca o token de renovação do cookie por um novo e devolve um token de acesso novo.</summary>
    [HttpPost("refresh")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RefreshSession(RefreshCookie.Read(Request)), cancellationToken);
        if (result.IsSuccess)
            return StartSession(result.Value);

        RefreshCookie.Delete(Response);
        return this.ToProblem(result.Error);
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await sender.Send(new LogoutUser(RefreshCookie.Read(Request)), cancellationToken);
        RefreshCookie.Delete(Response);
        return NoContent();
    }

    private AuthResponse StartSession(AuthResult session)
    {
        RefreshCookie.Write(Response, session.RefreshToken, session.RefreshTokenExpiresAt);
        return AuthResponse.From(session);
    }
}

public sealed record RegisterRequest(string? Name, string? Email, string? Password, bool IsAdult, string? AcceptedTermsVersion)
{
    internal RegisterUser ToCommand() =>
        new(Name ?? string.Empty, Email ?? string.Empty, Password ?? string.Empty, IsAdult, AcceptedTermsVersion ?? string.Empty);
}

public sealed record LoginRequest(string? Email, string? Password);

/// <summary><c>pendingTermsVersion</c> vem preenchido quando a pessoa precisa aceitar uma versão nova dos termos.</summary>
public sealed record UserResponse(Guid Id, string Name, string Email, string? PendingTermsVersion)
{
    internal static UserResponse From(AuthenticatedUser user) => new(user.Id, user.Name, user.Email, user.PendingTermsVersion);
}

/// <summary>Sessão para o front. O token de renovação não aparece aqui: vai só no cookie HttpOnly.</summary>
public sealed record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt, UserResponse User)
{
    internal static AuthResponse From(AuthResult session) =>
        new(session.AccessToken, session.AccessTokenExpiresAt, UserResponse.From(session.User));
}
