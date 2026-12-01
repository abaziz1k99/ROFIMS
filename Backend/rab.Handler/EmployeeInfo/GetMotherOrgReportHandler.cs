using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetMotherOrgReportHandler
    : IRequestHandler<GetMotherOrgReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetMotherOrgReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetMotherOrgReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetMotherOrgReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
