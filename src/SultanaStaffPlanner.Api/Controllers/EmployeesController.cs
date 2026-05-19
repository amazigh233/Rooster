using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SultanaStaffPlanner.Application.Abstractions;
using SultanaStaffPlanner.Application.Employees;
using SultanaStaffPlanner.Domain.Enums;

namespace SultanaStaffPlanner.Api.Controllers;

[Authorize(Roles = "Owner,Manager")]
[Route("api/employees")]
public sealed class EmployeesController(IEmployeeService employees) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, [FromQuery] UserRole? role, [FromQuery] string? jobTitle, [FromQuery] bool includeInactive, CancellationToken cancellationToken) =>
        Ok(await employees.ListAsync(new EmployeeQuery(search, role, jobTitle, includeInactive), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken) =>
        FromResult(await employees.GetAsync(id, cancellationToken));

    [Authorize(Roles = "Owner")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeRequest request, CancellationToken cancellationToken) =>
        FromResult(await employees.CreateAsync(request, cancellationToken));

    [Authorize(Roles = "Owner")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken) =>
        FromResult(await employees.UpdateAsync(id, request, cancellationToken));

    [Authorize(Roles = "Owner")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken) =>
        FromResult(await employees.DeactivateAsync(id, cancellationToken));
}
