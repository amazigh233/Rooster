namespace SultanaStaffPlanner.Application.Audit;

public sealed record AuditLogDto(
    Guid Id,
    string EntityName,
    Guid EntityId,
    string Action,
    string? OldValue,
    string? NewValue,
    Guid ChangedByUserId,
    DateTimeOffset ChangedAt);
