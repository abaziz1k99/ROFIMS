using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetWingsReportHandler
    : IRequestHandler<GetWingsReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetWingsReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetWingsReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetWingsReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
