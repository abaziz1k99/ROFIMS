using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic long-stay family ("Stay over (N) Years"
/// and "Stay After Reliever Joined"). Routes to vw_DynamicReportLongStay; the
/// distinguishing filter rides on <see cref="DynamicReportRequest"/>
/// (RelieverJoinedOnly / MinStayValue + MinStayUnit).
/// </summary>
public record GetDynamicLongStayReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
