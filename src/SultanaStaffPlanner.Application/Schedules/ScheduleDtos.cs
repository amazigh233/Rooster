using System.ComponentModel.DataAnnotations;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Application.Schedules;

public sealed record ScheduleDto(
    Guid Id,
    int Year,
    int WeekNumber,
    ScheduleStatus Status,
    Guid CreatedByUserId,
    Guid? PublishedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? PublishedAt,
    IReadOnlyList<ScheduleShiftDto> Shifts);

public sealed record ScheduleShiftDto(
    Guid Id,
    Guid ScheduleId,
    Guid EmployeeId,
    string EmployeeName,
    DateOnly ShiftDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int BreakMinutes,
    string JobRole,
    string? Notes,
    decimal PlannedHours);

public sealed record CreateScheduleRequest(
    [Range(2024, 2100)] int Year,
    [Range(1, 53)] int WeekNumber);

public sealed record UpdateScheduleRequest(ScheduleStatus Status);

public sealed record CreateScheduleShiftRequest(
    Guid ScheduleId,
    Guid EmployeeId,
    DateOnly ShiftDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    [Range(0, 480)] int BreakMinutes,
    [Required] string JobRole,
    string? Notes);

public sealed record UpdateScheduleShiftRequest(
    Guid EmployeeId,
    DateOnly ShiftDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    [Range(0, 480)] int BreakMinutes,
    [Required] string JobRole,
    string? Notes);

public sealed record ScheduleHistoryQuery(
    int? Year,
    int? WeekNumber,
    DateOnly? From,
    DateOnly? To,
    Guid? EmployeeId,
    string? JobRole,
    ScheduleStatus? Status);

public sealed record ScheduleHistoryDto(
    Guid Id,
    int Year,
    int WeekNumber,
    ScheduleStatus Status,
    int EmployeeCount,
    decimal PlannedHours,
    decimal ActualWorkedHours,
    decimal DifferenceHours,
    Guid CreatedByUserId,
    Guid? PublishedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? PublishedAt);
