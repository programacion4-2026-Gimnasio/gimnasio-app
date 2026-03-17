using Microsoft.AspNetCore.Mvc;
using WebGimnasio.Api.Application.Common;

namespace WebGimnasio.Api.Extensions;

public static class OperationResultExtensions
{
    public static IActionResult ToActionResult<T>(this OperationResult<T> result)
    {
        return result.StatusCode switch
        {
            200 => new OkObjectResult(result),
            201 => new CreatedResult(string.Empty, result),
            400 => new BadRequestObjectResult(result),
            404 => new NotFoundObjectResult(result),
            409 => new ConflictObjectResult(result),
            429 => new ObjectResult(result) { StatusCode = 429 },
            _ => new ObjectResult(result) { StatusCode = 500 }
        };
    }
}
