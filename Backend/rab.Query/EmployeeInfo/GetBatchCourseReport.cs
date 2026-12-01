using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetBatchCourseReportRequest(BatchCourseReportRequest Request)
    : IRequest<ScopedReportResult<BatchCourseReportRow>>
{
    public string? CurrentUserId { get; init; }
}
