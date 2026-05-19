using System.Text;
using Microsoft.EntityFrameworkCore;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Dashboard;
using SultanaStaffPlanner.Application.Reports;
using SultanaStaffPlanner.Domain.Enums;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class ReportsService(StaffPlannerDbContext db, ICurrentUser currentUser) : IReportsService
{
    public async Task<DashboardDto> DashboardAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);
        var weekStart = today.AddDays(-((int)DateTimeOffset.UtcNow.DayOfWeek + 6) % 7);
        var weekEnd = weekStart.AddDays(6);
        var statuses = await db.TimeClockEntries.AsNoTracking()
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.WorkDate == today)
            .ToListAsync(cancellationToken);

        var plannedToday = await db.ScheduleShifts.AsNoTracking()
            .Include(x => x.Schedule)
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.ShiftDate == today && x.Schedule != null && x.Schedule.Status == ScheduleStatus.Published)
            .ToListAsync(cancellationToken);

        var weekShifts = await db.ScheduleShifts.AsNoTracking()
            .Include(x => x.Schedule)
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.ShiftDate >= weekStart && x.ShiftDate <= weekEnd && x.Schedule != null && x.Schedule.Status == ScheduleStatus.Published)
            .ToListAsync(cancellationToken);

        var weekEntries = await db.TimeClockEntries.AsNoTracking()
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.WorkDate >= weekStart && x.WorkDate <= weekEnd)
            .ToListAsync(cancellationToken);

        var forgotten = statuses.Count(x => x.ClockOutTime == null && DateTimeOffset.UtcNow - x.ClockInTime > TimeSpan.FromHours(12));
        var warnings = statuses
            .Where(x => x.ClockOutTime == null && DateTimeOffset.UtcNow - x.ClockInTime > TimeSpan.FromHours(12))
            .Select(x => $"Open inklok langer dan 12 uur: {x.EmployeeId}")
            .ToList();

        var plannedHours = weekShifts.Sum(Mapping.CalculatePlannedHours);
        var actualWeek = weekEntries.Sum(x => x.TotalWorkedMinutes) / 60m;

        return new DashboardDto(
            statuses.Count(x => x.Status == TimeClockStatus.ClockedIn),
            statuses.Count(x => x.Status == TimeClockStatus.OnBreak),
            plannedToday.Count(x => statuses.All(e => e.EmployeeId != x.EmployeeId)),
            statuses.Count(x => x.IsLate),
            forgotten,
            Math.Round(statuses.Sum(x => x.TotalWorkedMinutes) / 60m, 2),
            Math.Round(actualWeek, 2),
            Math.Round(plannedHours, 2),
            Math.Round(actualWeek - plannedHours, 2),
            warnings);
    }

    public Task<IReadOnlyList<ReportRowDto>> DailyAsync(ReportQuery query, CancellationToken cancellationToken) =>
        BuildRowsAsync(query, cancellationToken);

    public Task<IReadOnlyList<ReportRowDto>> WeeklyAsync(ReportQuery query, CancellationToken cancellationToken) =>
        BuildRowsAsync(query, cancellationToken);

    public Task<IReadOnlyList<ReportRowDto>> MonthlyAsync(ReportQuery query, CancellationToken cancellationToken) =>
        BuildRowsAsync(query, cancellationToken);

    public Task<IReadOnlyList<ReportRowDto>> EmployeeAsync(Guid employeeId, ReportQuery query, CancellationToken cancellationToken) =>
        BuildRowsAsync(query with { EmployeeId = employeeId }, cancellationToken);

    public async Task<byte[]> ExportCsvAsync(ReportQuery query, CancellationToken cancellationToken)
    {
        var rows = await BuildRowsAsync(query, cancellationToken);
        var csv = new StringBuilder();
        csv.AppendLine("WorkDate,EmployeeId,EmployeeName,PlannedHours,ActualHours,BreakHours,OvertimeHours,IsLate,IsEarlyClockOut,ManualCorrectionCount");
        foreach (var row in rows)
        {
            csv.AppendLine($"{row.WorkDate},{row.EmployeeId},{Escape(row.EmployeeName)},{row.PlannedHours},{row.ActualHours},{row.BreakHours},{row.OvertimeHours},{row.IsLate},{row.IsEarlyClockOut},{row.ManualCorrectionCount}");
        }

        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    private async Task<IReadOnlyList<ReportRowDto>> BuildRowsAsync(ReportQuery query, CancellationToken cancellationToken)
    {
        var from = query.From ?? DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);
        var to = query.To ?? from;

        var entries = db.TimeClockEntries.AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.ScheduleShift)
            .Include(x => x.Events)
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.WorkDate >= from && x.WorkDate <= to);

        if (query.EmployeeId is not null)
        {
            entries = entries.Where(x => x.EmployeeId == query.EmployeeId.Value);
        }

        var list = await entries.OrderBy(x => x.WorkDate).ThenBy(x => x.Employee!.FirstName).ToListAsync(cancellationToken);

        return list.Select(x =>
        {
            var planned = x.ScheduleShift is null ? 0m : Mapping.CalculatePlannedHours(x.ScheduleShift);
            var actual = x.TotalWorkedMinutes / 60m;
            var breaks = x.TotalBreakMinutes / 60m;
            return new ReportRowDto(
                x.WorkDate,
                x.EmployeeId,
                $"{x.Employee?.FirstName} {x.Employee?.LastName}".Trim(),
                Math.Round(planned, 2),
                Math.Round(actual, 2),
                Math.Round(breaks, 2),
                Math.Round(Math.Max(0, actual - planned), 2),
                x.IsLate,
                x.IsEarlyClockOut,
                x.Events.Count(e => e.EventType == TimeClockEventType.ManualCorrection));
        }).ToList();
    }

    private static string Escape(string value) => value.Contains(',') ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
}
