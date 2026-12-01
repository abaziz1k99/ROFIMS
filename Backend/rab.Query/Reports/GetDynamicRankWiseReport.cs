using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the "Rank-wise Report". Reuses vw_DynamicReportNearHome
/// (no AOR filter). The frontend requires a single Mother Org + Rank, passed as
/// Criteria.
/// </summary>
public record GetDynamicRankWiseReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
