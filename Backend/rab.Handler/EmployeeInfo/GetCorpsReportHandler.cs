using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetCorpsReportHandler
    : IRequestHandler<GetCorpsReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetCorpsReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetCorpsReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetCorpsReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
