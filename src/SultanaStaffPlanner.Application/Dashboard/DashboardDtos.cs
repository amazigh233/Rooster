namespace SultanaStaffPlanner.Application.Dashboard;

public sealed record DashboardDto(
    int PresentCount,
    int OnBreakCount,
    int NoShowCount,
    int LateCount,
    int ForgottenClockOutCount,
    decimal TotalWorkedHoursToday,
    decimal TotalWorkedHoursThisWeek,
    decimal PlannedHoursThisWeek,
    decimal ActualVsPlannedDifference,
    IReadOnlyList<string> Warnings);
