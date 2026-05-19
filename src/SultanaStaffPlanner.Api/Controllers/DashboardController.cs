using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Abstractions;

namespace SultanaStaffPlanner.Api.Controllers;

[Authorize(Roles = "Owner,Manager")]
[Route("api/dashboard")]
public sealed class DashboardController(IReportsService reports) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        Ok(await reports.DashboardAsync(cancellationToken));
}
