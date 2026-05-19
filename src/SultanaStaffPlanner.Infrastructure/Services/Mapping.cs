using SultanaStaffPlanner.Application.Audit;
using SultanaStaffPlanner.Application.Employees;
using SultanaStaffPlanner.Application.Schedules;
using SultanaStaffPlanner.Domain.Entities;

namespace SultanaStaffPlanner.Infrastructure.Services;

internal static class Mapping
{
    public static EmployeeDto ToDto(this Employee employee, User? user = null) =>
        new(
            employee.Id,
            employee.FirstName,
            employee.LastName,
            employee.Email,
            employee.PhoneNumber,
            user?.Role,
            employee.JobTitle,
            employee.HourlyRate,
            employee.IsActive,
            employee.CreatedAt,
            employee.UpdatedAt);

    public static ScheduleShiftDto ToDto(this ScheduleShift shift) =>
        new(
            shift.Id,
            shift.ScheduleId,
            shift.EmployeeId,
            $"{shift.Employee?.FirstName} {shift.Employee?.LastName}".Trim(),
            shift.ShiftDate,
            shift.StartTime,
            shift.EndTime,
            shift.BreakMinutes,
            shift.JobRole,
            shift.Notes,
            CalculatePlannedHours(shift));

    public static ScheduleDto ToDto(this Schedule schedule) =>
        new(
            schedule.Id,
            schedule.Year,
            schedule.WeekNumber,
            schedule.Status,
            schedule.CreatedByUserId,
            schedule.PublishedByUserId,
            schedule.CreatedAt,
            schedule.UpdatedAt,
            schedule.PublishedAt,
            schedule.Shifts.OrderBy(x => x.ShiftDate).ThenBy(x => x.StartTime).Select(x => x.ToDto()).ToList());

    public static AuditLogDto ToDto(this AuditLog log) =>
        new(log.Id, log.EntityName, log.EntityId, log.Action, log.OldValue, log.NewValue, log.ChangedByUserId, log.ChangedAt);

    public static decimal CalculatePlannedHours(ScheduleShift shift)
    {
        var minutes = (shift.EndTime.ToTimeSpan() - shift.StartTime.ToTimeSpan()).TotalMinutes - shift.BreakMinutes;
        if (minutes < 0)
        {
            minutes += TimeSpan.FromHours(24).TotalMinutes;
        }

        return Math.Round((decimal)minutes / 60m, 2);
    }
}
