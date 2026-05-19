using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Abstractions;

namespace SultanaStaffPlanner.Api.Controllers;

[Authorize(Roles = "Owner")]
[Route("api/audit-logs")]
public sealed class AuditLogsController(IAuditLogService auditLogs) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await auditLogs.ListAsync(cancellationToken));
}
