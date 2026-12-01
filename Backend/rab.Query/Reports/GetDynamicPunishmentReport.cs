using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic "Punishment Report" (#23). Routes to
/// vw_DynamicReportPunishment. Member-type access scope is intentionally not
/// applied (member type remains available as a column / optional filter).
/// </summary>
public record GetDynamicPunishmentReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
