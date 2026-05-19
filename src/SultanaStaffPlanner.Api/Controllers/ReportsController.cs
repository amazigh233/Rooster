using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Reports;

namespace SultanaStaffPlanner.Api.Controllers;

[Authorize(Roles = "Owner,Manager")]
[Route("api/reports")]
public sealed class ReportsController(IReportsService reports) : ApiControllerBase
{
    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? employeeId, CancellationToken cancellationToken) =>
        Ok(await reports.DailyAsync(new ReportQuery(from, to, employeeId), cancellationToken));

    [HttpGet("weekly")]
    public async Task<IActionResult> Weekly([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? employeeId, CancellationToken cancellationToken) =>
        Ok(await reports.WeeklyAsync(new ReportQuery(from, to, employeeId), cancellationToken));

    [HttpGet("monthly")]
    public async Task<IActionResult> Monthly([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? employeeId, CancellationToken cancellationToken) =>
        Ok(await reports.MonthlyAsync(new ReportQuery(from, to, employeeId), cancellationToken));

    [HttpGet("employee/{employeeId:guid}")]
    public async Task<IActionResult> Employee(Guid employeeId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken) =>
        Ok(await reports.EmployeeAsync(employeeId, new ReportQuery(from, to, employeeId), cancellationToken));

    [HttpGet("export.csv")]
    public async Task<IActionResult> ExportCsv([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? employeeId, CancellationToken cancellationToken)
    {
        var bytes = await reports.ExportCsvAsync(new ReportQuery(from, to, employeeId), cancellationToken);
        return File(bytes, "text/csv", "sultana-staff-report.csv");
    }
}
