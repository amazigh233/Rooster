using SultanaStaffPlanner.Domain.Common;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Domain.Entities;

public sealed class Schedule : BaseEntity
{
    public int Year { get; set; }
    public int WeekNumber { get; set; }
    public ScheduleStatus Status { get; set; } = ScheduleStatus.Draft;
    public Guid CreatedByUserId { get; set; }
    public Guid? PublishedByUserId { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }

    public Restaurant? Restaurant { get; set; }
    public User? CreatedByUser { get; set; }
    public User? PublishedByUser { get; set; }
    public ICollection<ScheduleShift> Shifts { get; set; } = new List<ScheduleShift>();
}
