using Microsoft.EntityFrameworkCore;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.Schedules;
using SultanaStaffPlanner.Domain.Entities;
using SultanaStaffPlanner.Infrastructure.Persistence;

namespace SultanaStaffPlanner.Infrastructure.Services;

public sealed class ScheduleShiftService(StaffPlannerDbContext db, ICurrentUser currentUser, AuditWriter auditWriter) : IScheduleShiftService
{
    public async Task<OperationResult<ScheduleShiftDto>> CreateAsync(CreateScheduleShiftRequest request, CancellationToken cancellationToken)
    {
        if (request.EndTime == request.StartTime)
        {
            return OperationResult<ScheduleShiftDto>.Fail("Start- en eindtijd mogen niet gelijk zijn.");
        }

        var schedule = await db.Schedules.FirstOrDefaultAsync(x => x.Id == request.ScheduleId && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        if (schedule is null)
        {
            return OperationResult<ScheduleShiftDto>.Fail("Rooster niet gevonden.");
        }

        var employeeExists = await db.Employees.AnyAsync(x => x.Id == request.EmployeeId && x.RestaurantId == currentUser.RestaurantId && x.IsActive, cancellationToken);
        if (!employeeExists)
        {
            return OperationResult<ScheduleShiftDto>.Fail("Medewerker niet gevonden of niet actief.");
        }

        var shift = new ScheduleShift
        {
            RestaurantId = currentUser.RestaurantId,
            ScheduleId = request.ScheduleId,
            EmployeeId = request.EmployeeId,
            ShiftDate = request.ShiftDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            BreakMinutes = request.BreakMinutes,
            JobRole = request.JobRole.Trim(),
            Notes = request.Notes?.Trim()
        };

        db.ScheduleShifts.Add(shift);
        auditWriter.Add("ScheduleShift", shift.Id, "ShiftCreated", null, request);
        await db.SaveChangesAsync(cancellationToken);

        await db.Entry(shift).Reference(x => x.Employee).LoadAsync(cancellationToken);
        return OperationResult<ScheduleShiftDto>.Ok(shift.ToDto());
    }

    public async Task<OperationResult<ScheduleShiftDto>> UpdateAsync(Guid id, UpdateScheduleShiftRequest request, CancellationToken cancellationToken)
    {
        var shift = await db.ScheduleShifts.Include(x => x.Employee).FirstOrDefaultAsync(x => x.Id == id && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        if (shift is null)
        {
            return OperationResult<ScheduleShiftDto>.Fail("Shift niet gevonden.");
        }

        var oldValue = shift.ToDto();
        shift.EmployeeId = request.EmployeeId;
        shift.ShiftDate = request.ShiftDate;
        shift.StartTime = request.StartTime;
        shift.EndTime = request.EndTime;
        shift.BreakMinutes = request.BreakMinutes;
        shift.JobRole = request.JobRole.Trim();
        shift.Notes = request.Notes?.Trim();

        auditWriter.Add("ScheduleShift", shift.Id, "ShiftUpdated", oldValue, request);
        await db.SaveChangesAsync(cancellationToken);

        await db.Entry(shift).Reference(x => x.Employee).LoadAsync(cancellationToken);
        return OperationResult<ScheduleShiftDto>.Ok(shift.ToDto());
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var shift = await db.ScheduleShifts.FirstOrDefaultAsync(x => x.Id == id && x.RestaurantId == currentUser.RestaurantId, cancellationToken);
        if (shift is null)
        {
            return OperationResult.Fail("Shift niet gevonden.");
        }

        db.ScheduleShifts.Remove(shift);
        auditWriter.Add("ScheduleShift", shift.Id, "ShiftDeleted", shift, null);
        await db.SaveChangesAsync(cancellationToken);
        return OperationResult.Ok();
    }
}
