using Microsoft.AspNetCore.Mvc;
using StartTI.Application.Abstractions;

namespace StartTI.Api.Controllers;

[ApiController]
[Route("api/system")]
public sealed class SystemController(IApplicationInfo applicationInfo) : ControllerBase
{
    /// <summary>Nome, versão e ambiente da API. Usado pelo front para mostrar o status da conexão.</summary>
    [HttpGet("info")]
    [ProducesResponseType<SystemInfoResponse>(StatusCodes.Status200OK)]
    public ActionResult<SystemInfoResponse> GetInfo() =>
        new SystemInfoResponse(applicationInfo.Name, applicationInfo.Version, applicationInfo.Environment);
}

public sealed record SystemInfoResponse(string Name, string Version, string Environment);
