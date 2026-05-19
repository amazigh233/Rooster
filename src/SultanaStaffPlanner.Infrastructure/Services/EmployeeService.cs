using Microsoft.EntityFrameworkCore;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.Employees;
using SultanaStaffPlanner.Domain.Entities;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class EmployeeService(StaffPlannerDbContext db, ICurrentUser currentUser, AuditWriter auditWriter) : IEmployeeService
{
    public async Task<IReadOnlyList<EmployeeDto>> ListAsync(EmployeeQuery query, CancellationToken cancellationToken)
    {
        var employees = db.Employees.AsNoTracking().Where(x => x.RestaurantId == currentUser.RestaurantId);

        if (!query.IncludeInactive)
        {
            employees = employees.Where(x => x.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLowerInvariant();
            employees = employees.Where(x =>
                x.FirstName.ToLower().Contains(search)
                || x.LastName.ToLower().Contains(search)
                || x.Email.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(query.JobTitle))
        {
            employees = employees.Where(x => x.JobTitle == query.JobTitle);
        }

        var users = await db.Users.AsNoTracking()
            .Where(x => x.RestaurantId == currentUser.RestaurantId)
            .Where(x => x.EmployeeId != null)
            .ToDictionaryAsync(x => x.EmployeeId!.Value, cancellationToken);

        var list = await employees.OrderBy(x => x.FirstName).ThenBy(x => x.LastName).ToListAsync(cancellationToken);

        if (query.Role is not null)
        {
            list = list.Where(x => users.TryGetValue(x.Id, out var user) && user.Role == query.Role).ToList();
        }

        return list.Select(x => x.ToDto(users.GetValueOrDefault(x.Id))).ToList();
    }

    public async Task<OperationResult<EmployeeDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await db.Employees.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        if (employee is null)
        {
            return OperationResult<EmployeeDto>.Fail("Medewerker niet gevonden.");
        }

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.EmployeeId == employee.Id, cancellationToken);
        return OperationResult<EmployeeDto>.Ok(employee.ToDto(user));
    }

    public async Task<OperationResult<EmployeeDto>> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Employees.AnyAsync(x => x.RestaurantId == currentUser.RestaurantId && x.Email == email, cancellationToken))
        {
            return OperationResult<EmployeeDto>.Fail("Er bestaat al een medewerker met dit e-mailadres.");
        }

        var employee = new Employee
        {
            RestaurantId = currentUser.RestaurantId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber?.Trim(),
            JobTitle = request.JobTitle.Trim(),
            HourlyRate = request.HourlyRate,
            IsActive = true
        };

        User? user = null;
        if (!string.IsNullOrWhiteSpace(request.TemporaryPassword))
        {
            user = new User
            {
                RestaurantId = currentUser.RestaurantId,
                EmployeeId = employee.Id,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.TemporaryPassword),
                Role = request.Role,
                IsActive = true
            };
            db.Users.Add(user);
        }

        db.Employees.Add(employee);
        auditWriter.Add("Employee", employee.Id, "EmployeeCreated", null, request);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<EmployeeDto>.Ok(employee.ToDto(user));
    }

    public async Task<OperationResult<EmployeeDto>> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(x => x.Id == id && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        if (employee is null)
        {
            return OperationResult<EmployeeDto>.Fail("Medewerker niet gevonden.");
        }

        var oldValue = employee.ToDto();
        employee.FirstName = request.FirstName.Trim();
        employee.LastName = request.LastName.Trim();
        employee.Email = request.Email.Trim().ToLowerInvariant();
        employee.PhoneNumber = request.PhoneNumber?.Trim();
        employee.JobTitle = request.JobTitle.Trim();
        employee.HourlyRate = request.HourlyRate;
        employee.IsActive = request.IsActive;

        var user = await db.Users.FirstOrDefaultAsync(x => x.EmployeeId == employee.Id && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        if (user is not null)
        {
            user.Email = employee.Email;
            user.Role = request.Role;
            user.IsActive = request.IsActive;
        }

        auditWriter.Add("Employee", employee.Id, "EmployeeUpdated", oldValue, request);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<EmployeeDto>.Ok(employee.ToDto(user));
    }

    public async Task<OperationResult> DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(x => x.Id == id && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        if (employee is null)
        {
            return OperationResult.Fail("Medewerker niet gevonden.");
        }

        employee.IsActive = false;
        var users = await db.Users.Where(x => x.EmployeeId == id && x.RestaurantId == currentUser.RestaurantId).ToListAsync(cancellationToken);
        foreach (var user in users)
        {
            user.IsActive = false;
        }

        auditWriter.Add("Employee", employee.Id, "EmployeeDeactivated", null, new { employee.Id, employee.Email });
        await db.SaveChangesAsync(cancellationToken);
        return OperationResult.Ok();
    }
}
