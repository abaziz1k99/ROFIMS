using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for per-employee dynamic reports (Member Appointment,
/// Course, Education, …). Routes to the per-employee view so multi-address
/// employees don't multiply row count. Same wire shape as
/// <see cref="GetDynamicEmployeeReport"/>.
/// </summary>
public record GetDynamicEmployeeBaseReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
