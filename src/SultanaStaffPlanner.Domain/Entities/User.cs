using SultanaStaffPlanner.Domain.Common;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Domain.Entities;

public sealed class User : BaseEntity
{
    public Guid? EmployeeId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Employee;
    public bool IsActive { get; set; } = true;

    public Restaurant? Restaurant { get; set; }
    public Employee? Employee { get; set; }
}
