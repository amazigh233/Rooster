using SultanaStaffPlanner.Application.Audit;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface IAuditLogService
{
    Task<IReadOnlyList<AuditLogDto>> ListAsync(CancellationToken cancellationToken);
}
