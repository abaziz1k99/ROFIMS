using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the dynamic RFTS-completion report. Employee columns
/// come from vw_DynamicReportEmployeeBase; the Completed/NotCompleted toggle +
/// course-window filters ride on <see cref="DynamicReportRequest"/>
/// (RftsCompletionStatus / RftsCourseNo / RftsDateFrom / RftsDateTo).
/// </summary>
public record GetDynamicRftsReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
