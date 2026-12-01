using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic "Unit Durations" report (one row per
/// posting stint). Routes to vw_DynamicReportUnitDuration; requires
/// <c>StintUnitId</c> with an optional overlap window on the request.
/// </summary>
public record GetDynamicUnitDurationReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
