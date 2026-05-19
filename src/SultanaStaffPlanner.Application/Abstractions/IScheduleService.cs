using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.Schedules;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface IScheduleService
{
    Task<IReadOnlyList<ScheduleDto>> ListAsync(CancellationToken cancellationToken);
    Task<OperationResult<ScheduleDto>> GetWeekAsync(int year, int weekNumber, CancellationToken cancellationToken);
    Task<IReadOnlyList<ScheduleHistoryDto>> HistoryAsync(ScheduleHistoryQuery query, CancellationToken cancellationToken);
    Task<OperationResult<ScheduleDto>> CreateAsync(CreateScheduleRequest request, CancellationToken cancellationToken);
    Task<OperationResult<ScheduleDto>> UpdateAsync(Guid id, UpdateScheduleRequest request, CancellationToken cancellationToken);
    Task<OperationResult<ScheduleDto>> PublishAsync(Guid id, CancellationToken cancellationToken);
    Task<OperationResult<ScheduleDto>> CopyFromPreviousWeekAsync(int year, int weekNumber, CancellationToken cancellationToken);
}
