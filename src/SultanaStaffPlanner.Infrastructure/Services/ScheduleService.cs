using Microsoft.EntityFrameworkCore;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.Schedules;
using SultanaStaffPlanner.Domain.Entities;
using SultanaStaffPlanner.Domain.Enums;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class ScheduleService(StaffPlannerDbContext db, ICurrentUser currentUser, AuditWriter auditWriter) : IScheduleService
{
    public async Task<IReadOnlyList<ScheduleDto>> ListAsync(CancellationToken cancellationToken)
    {
        var schedules = await ScheduleQuery()
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.WeekNumber)
            .Take(80)
            .ToListAsync(cancellationToken);

        return schedules.Select(x => x.ToDto()).ToList();
    }

    public async Task<OperationResult<ScheduleDto>> GetWeekAsync(int year, int weekNumber, CancellationToken cancellationToken)
    {
        var query = ScheduleQuery().Where(x => x.Year == year && x.WeekNumber == weekNumber);
        if (currentUser.Role == UserRole.Employee)
        {
            query = query.Where(x => x.Status == ScheduleStatus.Published);
        }

        var schedule = await query.FirstOrDefaultAsync(cancellationToken);
        if (schedule is null)
        {
            return OperationResult<ScheduleDto>.Fail("Rooster niet gevonden.");
        }

        if (currentUser.Role == UserRole.Employee && currentUser.EmployeeId is not null)
        {
            schedule.Shifts = schedule.Shifts.Where(x => x.EmployeeId == currentUser.EmployeeId.Value).ToList();
        }

        return OperationResult<ScheduleDto>.Ok(schedule.ToDto());
    }

    public async Task<IReadOnlyList<ScheduleHistoryDto>> HistoryAsync(ScheduleHistoryQuery query, CancellationToken cancellationToken)
    {
        var schedules = ScheduleQuery();

        if (query.Year is not null)
        {
            schedules = schedules.Where(x => x.Year == query.Year.Value);
        }

        if (query.WeekNumber is not null)
        {
            schedules = schedules.Where(x => x.WeekNumber == query.WeekNumber.Value);
        }

        if (query.Status is not null)
        {
            schedules = schedules.Where(x => x.Status == query.Status.Value);
        }

        if (query.EmployeeId is not null)
        {
            schedules = schedules.Where(x => x.Shifts.Any(s => s.EmployeeId == query.EmployeeId.Value));
        }

        if (!string.IsNullOrWhiteSpace(query.JobRole))
        {
            schedules = schedules.Where(x => x.Shifts.Any(s => s.JobRole == query.JobRole));
        }

        if (query.From is not null)
        {
            schedules = schedules.Where(x => x.Shifts.Any(s => s.ShiftDate >= query.From.Value));
        }

        if (query.To is not null)
        {
            schedules = schedules.Where(x => x.Shifts.Any(s => s.ShiftDate <= query.To.Value));
        }

        var scheduleList = await schedules.OrderByDescending(x => x.Year).ThenByDescending(x => x.WeekNumber).ToListAsync(cancellationToken);
        var scheduleIds = scheduleList.SelectMany(x => x.Shifts).Select(x => x.Id).ToList();
        var actuals = await db.TimeClockEntries.AsNoTracking()
            .Where(x => x.RestaurantId == currentUser.RestaurantId && x.ScheduleShiftId != null && scheduleIds.Contains(x.ScheduleShiftId.Value))
            .GroupBy(x => x.ScheduleShiftId)
            .Select(x => new { ShiftId = x.Key!.Value, Minutes = x.Sum(e => e.TotalWorkedMinutes) })
            .ToDictionaryAsync(x => x.ShiftId, x => x.Minutes, cancellationToken);

        return scheduleList.Select(schedule =>
        {
            var planned = schedule.Shifts.Sum(Mapping.CalculatePlannedHours);
            var actual = schedule.Shifts.Sum(x => actuals.GetValueOrDefault(x.Id)) / 60m;
            return new ScheduleHistoryDto(
                schedule.Id,
                schedule.Year,
                schedule.WeekNumber,
                schedule.Status,
                schedule.Shifts.Select(x => x.EmployeeId).Distinct().Count(),
                Math.Round(planned, 2),
                Math.Round(actual, 2),
                Math.Round(actual - planned, 2),
                schedule.CreatedByUserId,
                schedule.PublishedByUserId,
                schedule.CreatedAt,
                schedule.UpdatedAt,
                schedule.PublishedAt);
        }).ToList();
    }

    public async Task<OperationResult<ScheduleDto>> CreateAsync(CreateScheduleRequest request, CancellationToken cancellationToken)
    {
        if (await db.Schedules.AnyAsync(x => x.RestaurantId == currentUser.RestaurantId && x.Year == request.Year && x.WeekNumber == request.WeekNumber, cancellationToken))
        {
            return OperationResult<ScheduleDto>.Fail("Er bestaat al een rooster voor deze week.");
        }

        var schedule = new Schedule
        {
            RestaurantId = currentUser.RestaurantId,
            Year = request.Year,
            WeekNumber = request.WeekNumber,
            CreatedByUserId = currentUser.UserId,
            Status = ScheduleStatus.Draft
        };

        db.Schedules.Add(schedule);
        auditWriter.Add("Schedule", schedule.Id, "ScheduleCreated", null, request);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<ScheduleDto>.Ok(schedule.ToDto());
    }

    public async Task<OperationResult<ScheduleDto>> UpdateAsync(Guid id, UpdateScheduleRequest request, CancellationToken cancellationToken)
    {
        var schedule = await ScheduleQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (schedule is null)
        {
            return OperationResult<ScheduleDto>.Fail("Rooster niet gevonden.");
        }

        var oldStatus = schedule.Status;
        schedule.Status = request.Status;
        auditWriter.Add("Schedule", schedule.Id, "ScheduleUpdated", new { oldStatus }, request);
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<ScheduleDto>.Ok(schedule.ToDto());
    }

    public async Task<OperationResult<ScheduleDto>> PublishAsync(Guid id, CancellationToken cancellationToken)
    {
        var schedule = await ScheduleQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (schedule is null)
        {
            return OperationResult<ScheduleDto>.Fail("Rooster niet gevonden.");
        }

        schedule.Status = ScheduleStatus.Published;
        schedule.PublishedAt = DateTimeOffset.UtcNow;
        schedule.PublishedByUserId = currentUser.UserId;
        auditWriter.Add("Schedule", schedule.Id, "SchedulePublished", null, new { schedule.Year, schedule.WeekNumber });
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<ScheduleDto>.Ok(schedule.ToDto());
    }

    public async Task<OperationResult<ScheduleDto>> CopyFromPreviousWeekAsync(int year, int weekNumber, CancellationToken cancellationToken)
    {
        var previousYear = weekNumber == 1 ? year - 1 : year;
        var previousWeek = weekNumber == 1 ? 52 : weekNumber - 1;

        if (await db.Schedules.AnyAsync(x => x.RestaurantId == currentUser.RestaurantId && x.Year == year && x.WeekNumber == weekNumber, cancellationToken))
        {
            return OperationResult<ScheduleDto>.Fail("Doelweek bestaat al.");
        }

        var previous = await ScheduleQuery().FirstOrDefaultAsync(x => x.Year == previousYear && x.WeekNumber == previousWeek, cancellationToken);
        if (previous is null)
        {
            return OperationResult<ScheduleDto>.Fail("Vorige week niet gevonden.");
        }

        var schedule = new Schedule
        {
            RestaurantId = currentUser.RestaurantId,
            Year = year,
            WeekNumber = weekNumber,
            CreatedByUserId = currentUser.UserId,
            Status = ScheduleStatus.Draft
        };

        var dayOffset = 7;
        foreach (var shift in previous.Shifts)
        {
            schedule.Shifts.Add(new ScheduleShift
            {
                RestaurantId = currentUser.RestaurantId,
                EmployeeId = shift.EmployeeId,
                ShiftDate = shift.ShiftDate.AddDays(dayOffset),
                StartTime = shift.StartTime,
                EndTime = shift.EndTime,
                BreakMinutes = shift.BreakMinutes,
                JobRole = shift.JobRole,
                Notes = shift.Notes
            });
        }

        db.Schedules.Add(schedule);
        auditWriter.Add("Schedule", schedule.Id, "ScheduleCopiedFromPreviousWeek", null, new { year, weekNumber });
        await db.SaveChangesAsync(cancellationToken);

        return OperationResult<ScheduleDto>.Ok(schedule.ToDto());
    }

    private IQueryable<Schedule> ScheduleQuery() =>
        db.Schedules
            .Where(x => x.RestaurantId == currentUser.RestaurantId)
            .Include(x => x.Shifts)
            .ThenInclude(x => x.Employee);
}
