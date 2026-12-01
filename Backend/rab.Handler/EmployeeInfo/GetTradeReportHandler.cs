using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetTradeReportHandler
    : IRequestHandler<GetTradeReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetTradeReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetTradeReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetTradeReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
