using System.ComponentModel.DataAnnotations;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Application.Auth;

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public sealed record RegisterRequest(
    [Required] string RestaurantName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(10)] string Password,
    UserRole Role = UserRole.Owner,
    string? FirstName = null,
    string? LastName = null);

public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    Guid UserId,
    Guid RestaurantId,
    string Email,
    UserRole Role,
    Guid? EmployeeId);

public sealed record CurrentUserResponse(
    Guid UserId,
    Guid RestaurantId,
    string Email,
    UserRole Role,
    Guid? EmployeeId);
