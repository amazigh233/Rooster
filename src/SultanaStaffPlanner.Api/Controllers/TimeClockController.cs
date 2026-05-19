using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.TimeClock;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Api.Controllers;

[Authorize]
[Route("api/timeclock")]
public sealed class TimeClockController(ITimeClockService timeClock, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet("today")]
    public async Task<IActionResult> Today(CancellationToken cancellationToken) =>
        Ok(await timeClock.TodayAsync(cancellationToken));

    [HttpGet("status/{employeeId:guid}")]
    public async Task<IActionResult> Status(Guid employeeId, CancellationToken cancellationToken)
    {
        if (!CanAccess(employeeId)) return Forbid();
        return FromResult(await timeClock.StatusAsync(employeeId, cancellationToken));
    }

    [HttpPost("{employeeId:guid}/clock-in")]
    public async Task<IActionResult> ClockIn(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        if (!CanAccess(employeeId)) return Forbid();
        return FromResult(await timeClock.ClockInAsync(employeeId, request, cancellationToken));
    }

    [HttpPost("{employeeId:guid}/break-start")]
    public async Task<IActionResult> BreakStart(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        if (!CanAccess(employeeId)) return Forbid();
        return FromResult(await timeClock.BreakStartAsync(employeeId, request, cancellationToken));
    }

    [HttpPost("{employeeId:guid}/break-end")]
    public async Task<IActionResult> BreakEnd(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        if (!CanAccess(employeeId)) return Forbid();
        return FromResult(await timeClock.BreakEndAsync(employeeId, request, cancellationToken));
    }

    [HttpPost("{employeeId:guid}/clock-out")]
    public async Task<IActionResult> ClockOut(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        if (!CanAccess(employeeId)) return Forbid();
        return FromResult(await timeClock.ClockOutAsync(employeeId, request, cancellationToken));
    }

    [Authorize(Roles = "Owner,Manager")]
    [HttpPost("{entryId:guid}/manual-correction")]
    public async Task<IActionResult> ManualCorrection(Guid entryId, ManualCorrectionRequest request, CancellationToken cancellationToken) =>
        FromResult(await timeClock.ManualCorrectionAsync(entryId, request, cancellationToken));

    private bool CanAccess(Guid employeeId) =>
        currentUser.Role is UserRole.Owner or UserRole.Manager || currentUser.EmployeeId == employeeId;
}
