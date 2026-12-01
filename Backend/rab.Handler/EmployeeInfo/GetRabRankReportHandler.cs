using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetRabRankReportHandler
    : IRequestHandler<GetRabRankReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetRabRankReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetRabRankReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetRabRankReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
