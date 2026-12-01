using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetBatchCourseReportHandler
    : IRequestHandler<GetBatchCourseReportRequest, ScopedReportResult<BatchCourseReportRow>>
{
    private readonly IReportQuery _query;

    public GetBatchCourseReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<BatchCourseReportRow>> Handle(
        GetBatchCourseReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetBatchCourseReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
