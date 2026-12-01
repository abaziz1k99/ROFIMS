using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetRabUnitReportHandler
    : IRequestHandler<GetRabUnitReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetRabUnitReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetRabUnitReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetRabUnitReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
