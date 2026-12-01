using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic "Members Posted Near Home / Wife District"
/// report (#10). Routes to vw_DynamicReportNearHome; the own-OR-wife AOR match
/// is applied in the repository (RunNearHomeAsync).
/// </summary>
public record GetDynamicNearHomeReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
