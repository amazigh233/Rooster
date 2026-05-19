namespace SultanaStaffPlanner.Application.Reports;

public sealed record ReportQuery(DateOnly? From, DateOnly? To, Guid? EmployeeId);

public sealed record ReportRowDto(
    DateOnly WorkDate,
    Guid EmployeeId,
    string EmployeeName,
    decimal PlannedHours,
    decimal ActualHours,
    decimal BreakHours,
    decimal OvertimeHours,
    bool IsLate,
    bool IsEarlyClockOut,
    int ManualCorrectionCount);
