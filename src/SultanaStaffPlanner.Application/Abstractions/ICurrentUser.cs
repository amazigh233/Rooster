using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }
    Guid RestaurantId { get; }
    Guid? EmployeeId { get; }
    UserRole Role { get; }
    bool IsAuthenticated { get; }
}
