using SultanaStaffPlanner.Domain.Common;

namespace SultanaStaffPlanner.Domain.Entities;

public sealed class ScheduleShift : BaseEntity
{
    public Guid ScheduleId { get; set; }
    public Guid EmployeeId { get; set; }
    public DateOnly ShiftDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int BreakMinutes { get; set; }
    public string JobRole { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public Restaurant? Restaurant { get; set; }
    public Schedule? Schedule { get; set; }
    public Employee? Employee { get; set; }
}
