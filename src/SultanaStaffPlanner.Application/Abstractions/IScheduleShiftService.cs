using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.Schedules;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface IScheduleShiftService
{
    Task<OperationResult<ScheduleShiftDto>> CreateAsync(CreateScheduleShiftRequest request, CancellationToken cancellationToken);
    Task<OperationResult<ScheduleShiftDto>> UpdateAsync(Guid id, UpdateScheduleShiftRequest request, CancellationToken cancellationToken);
    Task<OperationResult> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
