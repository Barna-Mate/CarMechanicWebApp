using MechanicAPI.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MechanicAPI.Controllers;

[ApiController]
public class ErrorController : ControllerBase
{
    [Route("/error")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult HandleError()
    {
        var exception = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;

        return exception switch
        {
            EntityNotFoundException ex => NotFound(new { error = ex.Message }),
            ValidationRuleException ex => BadRequest(new { error = ex.Message }),
            _ => Problem(detail: exception?.Message)
        };
    }
}