using Microsoft.EntityFrameworkCore;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Audit;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class AuditLogService(StaffPlannerDbContext db, ICurrentUser currentUser) : IAuditLogService
{
    public async Task<IReadOnlyList<AuditLogDto>> ListAsync(CancellationToken cancellationToken)
    {
        var logs = await db.AuditLogs.AsNoTracking()
            .Where(x => x.RestaurantId == currentUser.RestaurantId)
            .OrderByDescending(x => x.ChangedAt)
            .Take(500)
            .ToListAsync(cancellationToken);

        return logs.Select(x => x.ToDto()).ToList();
    }
}
