using Microsoft.EntityFrameworkCore;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.TimeClock;
using SultanaStaffPlanner.Domain.Entities;
using SultanaStaffPlanner.Domain.Enums;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class TimeClockService(StaffPlannerDbContext db, ICurrentUser currentUser, AuditWriter auditWriter) : ITimeClockService
{
    public async Task<TimeClockTodayDto> TodayAsync(CancellationToken cancellationToken)
    {
        var employees = await db.Employees.AsNoTracking()
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.IsActive)
            .Where(x => currentUser.Role != UserRole.Employee || x.Id == currentUser.EmployeeId)
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ToListAsync(cancellationToken);

        var statuses = new List<EmployeeClockStatusDto>();
        foreach (var employee in employees)
        {
            statuses.Add(await BuildStatusAsync(employee.Id, cancellationToken));
        }

        return new TimeClockTodayDto(statuses, Math.Round(statuses.Sum(x => x.TotalWorkedMinutesToday) / 60m, 2));
    }

    public async Task<OperationResult<EmployeeClockStatusDto>> StatusAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        if (!await EmployeeExistsAsync(employeeId, cancellationToken))
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Medewerker niet gevonden.");
        }

        return OperationResult<EmployeeClockStatusDto>.Ok(await BuildStatusAsync(employeeId, cancellationToken));
    }

    public async Task<OperationResult<EmployeeClockStatusDto>> ClockInAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        if (!await EmployeeExistsAsync(employeeId, cancellationToken))
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Medewerker niet gevonden.");
        }

        var today = Today();
        var openEntry = await OpenEntry(employeeId).FirstOrDefaultAsync(cancellationToken);
        if (openEntry is not null)
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Medewerker is al ingeklokt.");
        }

        var plannedShift = await FindPlannedShiftAsync(employeeId, today, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var isLate = plannedShift is not null && now.TimeOfDay > plannedShift.StartTime.ToTimeSpan().Add(TimeSpan.FromMinutes(5));

        var entry = new TimeClockEntry
        {
            RestaurantId = currentUser.RestaurantId,
            EmployeeId = employeeId,
            ScheduleShiftId = plannedShift?.Id,
            WorkDate = today,
            ClockInTime = now,
            Status = TimeClockStatus.ClockedIn,
            IsUnplannedShift = plannedShift is null,
            IsLate = isLate,
            Notes = request.Reason
        };

        entry.Events.Add(new TimeClockEvent
        {
            RestaurantId = currentUser.RestaurantId,
            EmployeeId = employeeId,
            EventType = TimeClockEventType.ClockIn,
            EventTime = now,
            CreatedByUserId = currentUser.UserId,
            Reason = request.Reason
        });

        db.TimeClockEntries.Add(entry);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<EmployeeClockStatusDto>.Ok(await BuildStatusAsync(employeeId, cancellationToken));
    }

    public async Task<OperationResult<EmployeeClockStatusDto>> BreakStartAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        var entry = await OpenEntry(employeeId).Include(x => x.Events).FirstOrDefaultAsync(cancellationToken);
        if (entry is null)
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Je kunt geen pauze starten zonder in te klokken.");
        }

        if (entry.Status == TimeClockStatus.OnBreak)
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Er loopt al een pauze.");
        }

        entry.Status = TimeClockStatus.OnBreak;
        AddEvent(entry, TimeClockEventType.BreakStart, request.Reason);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<EmployeeClockStatusDto>.Ok(await BuildStatusAsync(employeeId, cancellationToken));
    }

    public async Task<OperationResult<EmployeeClockStatusDto>> BreakEndAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        var entry = await OpenEntry(employeeId).Include(x => x.Events).FirstOrDefaultAsync(cancellationToken);
        if (entry is null || entry.Status != TimeClockStatus.OnBreak)
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Er loopt geen pauze om te stoppen.");
        }

        entry.Status = TimeClockStatus.ClockedIn;
        AddEvent(entry, TimeClockEventType.BreakEnd, request.Reason);
        Recalculate(entry);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<EmployeeClockStatusDto>.Ok(await BuildStatusAsync(employeeId, cancellationToken));
    }

    public async Task<OperationResult<EmployeeClockStatusDto>> ClockOutAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken)
    {
        var entry = await OpenEntry(employeeId).Include(x => x.Events).Include(x => x.ScheduleShift).FirstOrDefaultAsync(cancellationToken);
        if (entry is null)
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Je kunt niet uitklokken zonder in te klokken.");
        }

        if (entry.Status == TimeClockStatus.OnBreak)
        {
            AddEvent(entry, TimeClockEventType.BreakEnd, "Pauze automatisch gestopt bij uitklokken.");
        }

        entry.ClockOutTime = DateTimeOffset.UtcNow;
        entry.Status = TimeClockStatus.ClockedOut;
        entry.IsEarlyClockOut = entry.ScheduleShift is not null
            && entry.ClockOutTime.Value.TimeOfDay < entry.ScheduleShift.EndTime.ToTimeSpan().Subtract(TimeSpan.FromMinutes(5));
        AddEvent(entry, TimeClockEventType.ClockOut, request.Reason);
        Recalculate(entry);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<EmployeeClockStatusDto>.Ok(await BuildStatusAsync(employeeId, cancellationToken));
    }

    public async Task<OperationResult<EmployeeClockStatusDto>> ManualCorrectionAsync(Guid entryId, ManualCorrectionRequest request, CancellationToken cancellationToken)
    {
        var entry = await db.TimeClockEntries
            .Include(x => x.Events)
            .FirstOrDefaultAsync(x => x.Id == entryId && x.RestaurantId == currentUser.RestaurantId, cancellationToken);

        if (entry is null)
        {
            return OperationResult<EmployeeClockStatusDto>.Fail("Tijdregistratie niet gevonden.");
        }

        var oldValue = new { entry.ClockInTime, entry.ClockOutTime, entry.TotalBreakMinutes, entry.TotalWorkedMinutes };
        if (request.ClockInTime is not null)
        {
            entry.ClockInTime = request.ClockInTime.Value;
        }

        if (request.ClockOutTime is not null)
        {
            entry.ClockOutTime = request.ClockOutTime.Value;
            entry.Status = TimeClockStatus.ClockedOut;
        }

        if (request.TotalBreakMinutes is not null)
        {
            entry.TotalBreakMinutes = request.TotalBreakMinutes.Value;
        }

        if (entry.ClockOutTime is not null)
        {
            entry.TotalWorkedMinutes = Math.Max(0, (int)(entry.ClockOutTime.Value - entry.ClockInTime).TotalMinutes - entry.TotalBreakMinutes);
        }

        AddEvent(entry, TimeClockEventType.ManualCorrection, request.Reason);
        auditWriter.Add("TimeClockEntry", entry.Id, "ManualCorrection", oldValue, request);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<EmployeeClockStatusDto>.Ok(await BuildStatusAsync(entry.EmployeeId, cancellationToken));
    }

    private IQueryable<TimeClockEntry> OpenEntry(Guid employeeId) =>
        db.TimeClockEntries.Where(x =>
            x.RestaurantId == currentUser.RestaurantId
            && x.EmployeeId == employeeId
            && x.ClockOutTime == null
            && (x.Status == TimeClockStatus.ClockedIn || x.Status == TimeClockStatus.OnBreak));

    private async Task<EmployeeClockStatusDto> BuildStatusAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        var today = Today();
        var employee = await db.Employees.AsNoTracking().FirstAsync(x => x.Id == employeeId && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        var entry = await db.TimeClockEntries.AsNoTracking()
            .Include(x => x.Events)
            .Include(x => x.ScheduleShift)
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.EmployeeId == employeeId && x.WorkDate == today)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        var planned = entry?.ScheduleShift ?? await FindPlannedShiftAsync(employeeId, today, cancellationToken);
        var lastAction = entry?.Events.OrderByDescending(x => x.EventTime).FirstOrDefault()?.EventTime;
        var worked = entry is null
            ? 0
            : entry.ClockOutTime is null
                ? Math.Max(0, (int)(DateTimeOffset.UtcNow - entry.ClockInTime).TotalMinutes - CalculateBreakMinutes(entry.Events))
                : entry.TotalWorkedMinutes;

        return new EmployeeClockStatusDto(
            employee.Id,
            $"{employee.FirstName} {employee.LastName}".Trim(),
            employee.JobTitle,
            entry?.Status ?? TimeClockStatus.NotClockedIn,
            entry?.Id,
            planned?.Id,
            planned?.StartTime,
            planned?.EndTime,
            lastAction,
            worked,
            entry?.IsLate ?? false,
            entry?.IsEarlyClockOut ?? false,
            entry?.IsUnplannedShift ?? false,
            entry?.ClockOutTime is null && entry is not null && DateTimeOffset.UtcNow - entry.ClockInTime > TimeSpan.FromHours(12));
    }

    private async Task<ScheduleShift?> FindPlannedShiftAsync(Guid employeeId, DateOnly date, CancellationToken cancellationToken) =>
        await db.ScheduleShifts
            .Include(x => x.Schedule)
            .Where(x =>
                x.RestaurantId == currentUser.RestaurantId
                && x.EmployeeId == employeeId
                && x.ShiftDate == date
                && x.Schedule != null
                && x.Schedule.Status == ScheduleStatus.Published)
            .OrderBy(x => x.StartTime)
            .FirstOrDefaultAsync(cancellationToken);

    private async Task<bool> EmployeeExistsAsync(Guid employeeId, CancellationToken cancellationToken) =>
        await db.Employees.AnyAsync(x => x.Id == employeeId && x.RestaurantId == currentUser.RestaurantId && x.IsActive, cancellationToken);

    private void AddEvent(TimeClockEntry entry, TimeClockEventType type, string? reason)
    {
        var clockEvent = new TimeClockEvent
        {
            RestaurantId = currentUser.RestaurantId,
            TimeClockEntryId = entry.Id,
            EmployeeId = entry.EmployeeId,
            EventType = type,
            EventTime = DateTimeOffset.UtcNow,
            CreatedByUserId = currentUser.UserId,
            Reason = reason
        };

        entry.Events.Add(clockEvent);
        db.Entry(clockEvent).State = EntityState.Added;
    }

    private static void Recalculate(TimeClockEntry entry)
    {
        entry.TotalBreakMinutes = CalculateBreakMinutes(entry.Events);
        var end = entry.ClockOutTime ?? DateTimeOffset.UtcNow;
        entry.TotalWorkedMinutes = Math.Max(0, (int)(end - entry.ClockInTime).TotalMinutes - entry.TotalBreakMinutes);
    }

    private static int CalculateBreakMinutes(IEnumerable<TimeClockEvent> events)
    {
        var ordered = events.OrderBy(x => x.EventTime).ToList();
        var total = 0;
        DateTimeOffset? start = null;

        foreach (var clockEvent in ordered)
        {
            if (clockEvent.EventType == TimeClockEventType.BreakStart)
            {
                start = clockEvent.EventTime;
            }

            if (clockEvent.EventType == TimeClockEventType.BreakEnd && start is not null)
            {
                total += Math.Max(0, (int)(clockEvent.EventTime - start.Value).TotalMinutes);
                start = null;
            }
        }

        return total;
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);
}
