using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic "Members on Leave" report (leave-application
/// / history). Routes to vw_DynamicReportLeave; the on-leave / leave-window
/// filter is applied in the repository (RunLeaveAsync).
/// </summary>
public record GetDynamicLeaveReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
