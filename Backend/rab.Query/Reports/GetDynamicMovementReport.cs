using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic "Members on Movement" report. Routes to
/// vw_DynamicReportMovement; the movement-type / order-type / reason /
/// destination / returned-state filter and the DateOfRelease window are applied
/// in the repository (RunMovementAsync).
/// </summary>
public record GetDynamicMovementReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
