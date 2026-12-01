using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetEducationReportHandler
    : IRequestHandler<GetEducationReportRequest, ScopedReportResult<EducationReportRow>>
{
    private readonly IReportQuery _query;

    public GetEducationReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<EducationReportRow>> Handle(
        GetEducationReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetEducationReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
