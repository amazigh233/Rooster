using SultanaStaffPlanner.Application.Dashboard;
using SultanaStaffPlanner.Application.Reports;

namespace SultanaStaffPlanner.Application.Abstractions;

public interface IReportsService
{
    Task<DashboardDto> DashboardAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ReportRowDto>> DailyAsync(ReportQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<ReportRowDto>> WeeklyAsync(ReportQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<ReportRowDto>> MonthlyAsync(ReportQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<ReportRowDto>> EmployeeAsync(Guid employeeId, ReportQuery query, CancellationToken cancellationToken);
    Task<byte[]> ExportCsvAsync(ReportQuery query, CancellationToken cancellationToken);
}
