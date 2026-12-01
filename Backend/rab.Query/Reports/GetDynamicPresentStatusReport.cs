using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the overall "Employee Present-Status Report". Routes to
/// vw_DynamicReportPresentStatus; the selected status rides on the request's
/// PresentStatusTypeFilter (null/empty = all statuses).
/// </summary>
public record GetDynamicPresentStatusReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
