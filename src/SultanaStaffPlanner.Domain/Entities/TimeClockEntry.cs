using SultanaStaffPlanner.Domain.Common;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Domain.Entities;

public sealed class TimeClockEntry : BaseEntity
{
    public Guid EmployeeId { get; set; }
    public Guid? ScheduleShiftId { get; set; }
    public DateOnly WorkDate { get; set; }
    public DateTimeOffset ClockInTime { get; set; }
    public DateTimeOffset? ClockOutTime { get; set; }
    public int TotalBreakMinutes { get; set; }
    public int TotalWorkedMinutes { get; set; }
    public TimeClockStatus Status { get; set; } = TimeClockStatus.ClockedIn;
    public bool IsUnplannedShift { get; set; }
    public bool IsLate { get; set; }
    public bool IsEarlyClockOut { get; set; }
    public string? Notes { get; set; }

    public Restaurant? Restaurant { get; set; }
    public Employee? Employee { get; set; }
    public ScheduleShift? ScheduleShift { get; set; }
    public ICollection<TimeClockEvent> Events { get; set; } = new List<TimeClockEvent>();
}
