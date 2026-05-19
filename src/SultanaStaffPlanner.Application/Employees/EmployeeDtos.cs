using System.ComponentModel.DataAnnotations;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Application.Employees;

public sealed record EmployeeDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? PhoneNumber,
    UserRole? Role,
    string JobTitle,
    decimal? HourlyRate,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record CreateEmployeeRequest(
    [Required] string FirstName,
    [Required] string LastName,
    [Required, EmailAddress] string Email,
    string? PhoneNumber,
    UserRole Role,
    [Required] string JobTitle,
    decimal? HourlyRate,
    string? TemporaryPassword);

public sealed record UpdateEmployeeRequest(
    [Required] string FirstName,
    [Required] string LastName,
    [Required, EmailAddress] string Email,
    string? PhoneNumber,
    UserRole Role,
    [Required] string JobTitle,
    decimal? HourlyRate,
    bool IsActive);

public sealed record EmployeeQuery(string? Search, UserRole? Role, string? JobTitle, bool IncludeInactive = false);
