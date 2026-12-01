using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the standalone Education report — one row per
/// (employee × education record). Same wire shape as
/// <see cref="GetDynamicEmployeeReport"/>; the handler routes to
/// <see cref="Interfaces.IDynamicReportQuery.RunEmployeeEducationAsync"/>.
/// </summary>
public record GetDynamicEmployeeEducationReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
