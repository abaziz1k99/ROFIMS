using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetOfficerTypeReportHandler
    : IRequestHandler<GetOfficerTypeReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetOfficerTypeReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetOfficerTypeReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetOfficerTypeReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
