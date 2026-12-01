using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetPresentStatusByMotherOrgReportHandler
    : IRequestHandler<GetPresentStatusByMotherOrgReportRequest, PresentStatusByMotherOrgReportResponse>
{
    private readonly IReportQuery _query;

    public GetPresentStatusByMotherOrgReportHandler(IReportQuery query)
    {
        _query = query;
    }

    public async Task<PresentStatusByMotherOrgReportResponse> Handle(
        GetPresentStatusByMotherOrgReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetPresentStatusByMotherOrgReportAsync(request.Request, cancellationToken);
    }
}
