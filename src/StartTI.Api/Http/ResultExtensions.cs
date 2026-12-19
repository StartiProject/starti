using Microsoft.AspNetCore.Mvc;
using StartTI.Domain.Common;

namespace StartTI.Api.Http;

/// <summary>Converte erros de negócio em respostas ProblemDetails (RFC 9457) com o status certo.</summary>
internal static class ResultExtensions
{
    public static ActionResult ToProblem(this ControllerBase controller, Error error)
    {
        if (error.Type == ErrorType.Validation)
        {
            var validation = new ValidationProblemDetails(error.Fields.ToDictionary(f => f.Key, f => f.Value))
            {
                Title = error.Message,
                Status = StatusCodes.Status400BadRequest,
            };
            validation.Extensions["code"] = error.Code;
            return controller.BadRequest(validation);
        }

        var status = error.Type switch
        {
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status400BadRequest,
        };

        var problem = new ProblemDetails { Title = error.Message, Status = status };
        problem.Extensions["code"] = error.Code;
        return new ObjectResult(problem) { StatusCode = status, ContentTypes = { "application/problem+json" } };
    }
}
