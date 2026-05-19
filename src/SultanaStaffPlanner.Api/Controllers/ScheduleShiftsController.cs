using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Schedules;

namespace SultanaStaffPlanner.Api.Controllers;

[Authorize(Roles = "Owner,Manager")]
[Route("api/schedule-shifts")]
public sealed class ScheduleShiftsController(IScheduleShiftService shifts) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateScheduleShiftRequest request, CancellationToken cancellationToken) =>
        FromResult(await shifts.CreateAsync(request, cancellationToken));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateScheduleShiftRequest request, CancellationToken cancellationToken) =>
        FromResult(await shifts.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        FromResult(await shifts.DeleteAsync(id, cancellationToken));
}
