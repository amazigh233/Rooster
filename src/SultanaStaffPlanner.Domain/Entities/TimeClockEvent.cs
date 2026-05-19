using SultanaStaffPlanner.Domain.Common;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Domain.Entities;

public sealed class TimeClockEvent : BaseEntity
{
    public Guid TimeClockEntryId { get; set; }
    public Guid EmployeeId { get; set; }
    public TimeClockEventType EventType { get; set; }
    public DateTimeOffset EventTime { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? Reason { get; set; }

    public Restaurant? Restaurant { get; set; }
    public TimeClockEntry? TimeClockEntry { get; set; }
    public Employee? Employee { get; set; }
    public User? CreatedByUser { get; set; }
}
