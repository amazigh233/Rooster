using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Auth;
using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Domain.Entities;
using SultanaStaffPlanner.Domain.Enums;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class AuthService(StaffPlannerDbContext db, IConfiguration configuration, ICurrentUser currentUser) : IAuthService
{
    public async Task<OperationResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email && x.IsActive, cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return OperationResult<AuthResponse>.Fail("Ongeldige e-mail of wachtwoord.");
        }

        return OperationResult<AuthResponse>.Ok(CreateToken(user));
    }

    public async Task<OperationResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (request.Role != UserRole.Owner)
        {
            return OperationResult<AuthResponse>.Fail("Alleen een owner registratie is toegestaan via deze endpoint.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            return OperationResult<AuthResponse>.Fail("Er bestaat al een gebruiker met dit e-mailadres.");
        }

        var restaurant = new Restaurant
        {
            Name = request.RestaurantName.Trim(),
            TimeZone = "Europe/Amsterdam"
        };

        var employee = new Employee
        {
            RestaurantId = restaurant.Id,
            FirstName = string.IsNullOrWhiteSpace(request.FirstName) ? "Owner" : request.FirstName.Trim(),
            LastName = string.IsNullOrWhiteSpace(request.LastName) ? request.RestaurantName.Trim() : request.LastName.Trim(),
            Email = email,
            JobTitle = "Owner"
        };

        var user = new User
        {
            RestaurantId = restaurant.Id,
            EmployeeId = employee.Id,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Owner,
            IsActive = true
        };

        db.Restaurants.Add(restaurant);
        db.Employees.Add(employee);
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<AuthResponse>.Ok(CreateToken(user));
    }

    public async Task<OperationResult<CurrentUserResponse>> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated)
        {
            return OperationResult<CurrentUserResponse>.Fail("Niet ingelogd.");
        }

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == currentUser.UserId && x.IsActive, cancellationToken);
        if (user is null)
        {
            return OperationResult<CurrentUserResponse>.Fail("Gebruiker niet gevonden.");
        }

        return OperationResult<CurrentUserResponse>.Ok(new CurrentUserResponse(user.Id, user.RestaurantId, user.Email, user.Role, user.EmployeeId));
    }

    private AuthResponse CreateToken(User user)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "SultanaStaffPlanner";
        var audience = configuration["Jwt:Audience"] ?? "SultanaStaffPlanner.Web";
        var secret = configuration["Jwt:Secret"] ?? throw new InvalidOperationException("Jwt:Secret is missing.");
        var expiresAt = DateTimeOffset.UtcNow.AddHours(12);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("restaurant_id", user.RestaurantId.ToString()),
            new Claim("employee_id", user.EmployeeId?.ToString() ?? string.Empty)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt,
            user.Id,
            user.RestaurantId,
            user.Email,
            user.Role,
            user.EmployeeId);
    }
}
