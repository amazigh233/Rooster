using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.TimeClock;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface ITimeClockService
{
    Task<TimeClockTodayDto> TodayAsync(CancellationToken cancellationToken);
    Task<OperationResult<EmployeeClockStatusDto>> StatusAsync(Guid employeeId, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeClockStatusDto>> ClockInAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeClockStatusDto>> BreakStartAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeClockStatusDto>> BreakEndAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeClockStatusDto>> ClockOutAsync(Guid employeeId, TimeClockActionRequest request, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeClockStatusDto>> ManualCorrectionAsync(Guid entryId, ManualCorrectionRequest request, CancellationToken cancellationToken);
}
