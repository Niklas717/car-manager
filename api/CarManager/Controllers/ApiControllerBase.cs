using CarManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarManager.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> GenerateActionResult<T>(ServiceResult<T> result)
    {
        return result.IsSuccess ? Ok(result.Data) : GenerateActionResult((ServiceResult)result);
    }

    protected ActionResult GenerateActionResult(ServiceResult result) => result.Status switch
    {
        ServiceStatus.Ok => NoContent(),
        ServiceStatus.NotFound => NotFound(result.Error),
        ServiceStatus.Invalid => BadRequest(result.Error),
        ServiceStatus.Conflict => Conflict(result.Error),
        _ => StatusCode(StatusCodes.Status500InternalServerError)
    };
}
