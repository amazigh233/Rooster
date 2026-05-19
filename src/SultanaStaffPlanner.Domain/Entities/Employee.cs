using SultanaStaffPlanner.Domain.Common;

namespace SultanaStaffPlanner.Domain.Entities;

public sealed class Employee : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public decimal? HourlyRate { get; set; }
    public bool IsActive { get; set; } = true;

    public Restaurant? Restaurant { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<ScheduleShift> ScheduleShifts { get; set; } = new List<ScheduleShift>();
    public ICollection<TimeClockEntry> TimeClockEntries { get; set; } = new List<TimeClockEntry>();
}
