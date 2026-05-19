using Microsoft.EntityFrameworkCore;
using SultanaStaffPlanner.Domain.Entities;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Infrastructure.Persistence;

public static class SeedData
{
    public static readonly Guid RestaurantId = Guid.Parse("8f939f2d-6030-4b5a-b984-0ee256fca04e");
    public static readonly Guid OwnerUserId = Guid.Parse("65746da4-7156-4b0f-90e2-723e9d3ef0c9");
    public static readonly Guid OwnerEmployeeId = Guid.Parse("5684fa9b-2ea4-4b7e-a78f-edbd364218df");

    public static async Task EnsureSeededAsync(StaffPlannerDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Restaurants.AnyAsync(cancellationToken))
        {
            return;
        }

        var restaurant = new Restaurant
        {
            Id = RestaurantId,
            Name = "Sultana BBQ",
            TimeZone = "Europe/Amsterdam"
        };

        var employee = new Employee
        {
            Id = OwnerEmployeeId,
            RestaurantId = RestaurantId,
            FirstName = "Sultana",
            LastName = "Owner",
            Email = "owner@sultanabbq.local",
            JobTitle = "Owner",
            IsActive = true
        };

        var user = new User
        {
            Id = OwnerUserId,
            RestaurantId = RestaurantId,
            EmployeeId = OwnerEmployeeId,
            Email = "owner@sultanabbq.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("ChangeMe!12345"),
            Role = UserRole.Owner,
            IsActive = true
        };

        db.Restaurants.Add(restaurant);
        db.Employees.Add(employee);
        db.Users.Add(user);

        await db.SaveChangesAsync(cancellationToken);
    }
}
