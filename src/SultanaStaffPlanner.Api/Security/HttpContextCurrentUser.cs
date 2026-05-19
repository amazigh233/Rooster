using System.Security.Claims;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Api.Security;

public sealed class HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public Guid UserId => TryReadGuid(ClaimTypes.NameIdentifier);
    public Guid RestaurantId => TryReadGuid("restaurant_id");
    public Guid? EmployeeId
    {
        get
        {
            var value = User?.FindFirstValue("employee_id");
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public UserRole Role => Enum.TryParse<UserRole>(User?.FindFirstValue(ClaimTypes.Role), out var role) ? role : UserRole.Employee;
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true && UserId != Guid.Empty && RestaurantId != Guid.Empty;

    private Guid TryReadGuid(string claimType)
    {
        var value = User?.FindFirstValue(claimType);
        return Guid.TryParse(value, out var id) ? id : Guid.Empty;
    }
}
