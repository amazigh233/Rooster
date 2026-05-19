using SultanaStaffPlanner.Application.Auth;
using SultanaStaffPlanner.Application.Common;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface IAuthService
{
    Task<OperationResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<OperationResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<OperationResult<CurrentUserResponse>> GetCurrentUserAsync(CancellationToken cancellationToken);
}
