using MediatR;
using ViewModels;

namespace Queries.Reports;

/// <summary>
/// Request envelope for the standalone Course report (under
/// individual-reports). One row per (employee × course). Same wire shape
/// as <see cref="GetDynamicEmployeeReport"/>; the handler routes to
/// <see cref="Interfaces.IDynamicReportQuery.RunEmployeeCourseAsync"/>
/// and resolves fields via <see cref="CourseReportFieldRegistry"/>.
/// </summary>
public record GetDynamicEmployeeCourseReport(
    DynamicReportRequest Request,
    string CurrentUserId)
    : IRequest<DynamicEmployeeReportResult>;
