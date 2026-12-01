using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic Death Member report. Routes to the
/// deceased view (one row per deceased member; the 'Deceased' present-status
/// filter is baked into the view). Same wire shape as
/// <see cref="GetDynamicEmployeeBaseReport"/>.
/// </summary>
public record GetDynamicDeceasedReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
