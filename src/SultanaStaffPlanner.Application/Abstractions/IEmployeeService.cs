using SultanaStaffPlanner.Application.Common;
using SultanaStaffPlanner.Application.Employees;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeDto>> ListAsync(EmployeeQuery query, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeDto>> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeDto>> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken);
    Task<OperationResult<EmployeeDto>> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken);
    Task<OperationResult> DeactivateAsync(Guid id, CancellationToken cancellationToken);
}
