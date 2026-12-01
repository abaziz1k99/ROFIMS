using MediatR;
using Queries.Reports;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic family-occupation report. Same shape as
/// <see cref="GetDynamicEmployeeReport"/>; the handler routes to
/// <see cref="Interfaces.IDynamicReportQuery.RunFamilyAsync"/> instead of
/// <see cref="Interfaces.IDynamicReportQuery.RunAsync"/>.
/// </summary>
public record GetDynamicFamilyReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
