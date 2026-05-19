using System.Text.Json;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Domain.Entities;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class AuditWriter(StaffPlannerDbContext db, ICurrentUser currentUser)
{
    public void Add(string entityName, Guid entityId, string action, object? oldValue = null, object? newValue = null)
    {
        if (!currentUser.IsAuthenticated)
        {
            return;
        }

        db.AuditLogs.Add(new AuditLog
        {
            RestaurantId = currentUser.RestaurantId,
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            OldValue = oldValue is null ? null : JsonSerializer.Serialize(oldValue),
            NewValue = newValue is null ? null : JsonSerializer.Serialize(newValue),
            ChangedByUserId = currentUser.UserId
        });
    }
}
