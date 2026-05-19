using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Common;

namespace SultanaStaffPlanner.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult FromResult(OperationResult result) =>
        result.Succeeded ? NoContent() : BadRequest(new { error = result.Error });

    protected IActionResult FromResult<T>(OperationResult<T> result) =>
        result.Succeeded && result.Value is not null ? Ok(result.Value) : BadRequest(new { error = result.Error });
}
