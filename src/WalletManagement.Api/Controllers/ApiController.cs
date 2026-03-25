using Microsoft.AspNetCore.Mvc;
using WalletManagement.Application.Common.Models;

namespace WalletManagement.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public abstract class ApiController : ControllerBase
{
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Type switch
        {
            ErrorType.NotFound => NotFound(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Validation => BadRequest(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Conflict => Conflict(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Unauthorized => Unauthorized(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Forbidden => StatusCode(403, new { error = result.Error.Code, message = result.Error.Message }),
            _ => StatusCode(500, new { error = result.Error.Code, message = result.Error.Message })
        };
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return Ok();

        return result.Error!.Type switch
        {
            ErrorType.NotFound => NotFound(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Validation => BadRequest(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Conflict => Conflict(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Unauthorized => Unauthorized(new { error = result.Error.Code, message = result.Error.Message }),
            ErrorType.Forbidden => StatusCode(403, new { error = result.Error.Code, message = result.Error.Message }),
            _ => StatusCode(500, new { error = result.Error.Code, message = result.Error.Message })
        };
    }
}
