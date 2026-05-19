using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Schedules;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Api.Controllers;

[Authorize]
[Route("api/schedules")]
public sealed class SchedulesController(IScheduleService schedules) : ApiControllerBase
{
    [Authorize(Roles = "Owner,Manager")]
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await schedules.ListAsync(cancellationToken));

    [HttpGet("week/{year:int}/{weekNumber:int}")]
    public async Task<IActionResult> Week(int year, int weekNumber, CancellationToken cancellationToken) =>
        FromResult(await schedules.GetWeekAsync(year, weekNumber, cancellationToken));

    [Authorize(Roles = "Owner,Manager")]
    [HttpGet("history")]
    public async Task<IActionResult> History([FromQuery] int? year, [FromQuery] int? weekNumber, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? employeeId, [FromQuery] string? jobRole, [FromQuery] ScheduleStatus? status, CancellationToken cancellationToken) =>
        Ok(await schedules.HistoryAsync(new ScheduleHistoryQuery(year, weekNumber, from, to, employeeId, jobRole, status), cancellationToken));

    [Authorize(Roles = "Owner,Manager")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateScheduleRequest request, CancellationToken cancellationToken) =>
        FromResult(await schedules.CreateAsync(request, cancellationToken));

    [Authorize(Roles = "Owner,Manager")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateScheduleRequest request, CancellationToken cancellationToken) =>
        FromResult(await schedules.UpdateAsync(id, request, cancellationToken));

    [Authorize(Roles = "Owner,Manager")]
    [HttpPost("{id:guid}/publish")]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken) =>
        FromResult(await schedules.PublishAsync(id, cancellationToken));

    [Authorize(Roles = "Owner,Manager")]
    [HttpPost("copy-from-previous-week")]
    public async Task<IActionResult> CopyFromPreviousWeek([FromQuery] int year, [FromQuery] int weekNumber, CancellationToken cancellationToken) =>
        FromResult(await schedules.CopyFromPreviousWeekAsync(year, weekNumber, cancellationToken));
}
