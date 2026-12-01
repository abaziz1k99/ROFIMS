using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic "Members on Joining Leave" report (#15).
/// Routes to vw_DynamicReportJoiningLeave; the on-leave / leave-window filter is
/// applied in the repository (RunJoiningLeaveAsync).
/// </summary>
public record GetDynamicJoiningLeaveReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
