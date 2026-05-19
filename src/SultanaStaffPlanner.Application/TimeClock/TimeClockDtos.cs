using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Application.TimeClock;

public sealed record TimeClockTodayDto(
    IReadOnlyList<EmployeeClockStatusDto> Employees,
    decimal TotalWorkedHoursToday);

public sealed record EmployeeClockStatusDto(
    Guid EmployeeId,
    string EmployeeName,
    string JobTitle,
    TimeClockStatus Status,
    Guid? EntryId,
    Guid? PlannedShiftId,
    TimeOnly? PlannedStart,
    TimeOnly? PlannedEnd,
    DateTimeOffset? LastClockAction,
    int TotalWorkedMinutesToday,
    bool IsLate,
    bool IsEarlyClockOut,
    bool IsUnplannedShift,
    bool HasOpenEntryOver12Hours);

public sealed record TimeClockActionRequest(string? Reason);

public sealed record ManualCorrectionRequest(
    DateTimeOffset? ClockInTime,
    DateTimeOffset? ClockOutTime,
    int? TotalBreakMinutes,
    string Reason);
