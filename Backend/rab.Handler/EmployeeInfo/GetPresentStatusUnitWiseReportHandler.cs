using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetPresentStatusUnitWiseReportHandler
    : IRequestHandler<GetPresentStatusUnitWiseReportRequest, PresentStatusUnitWiseReportResponse>
{
    private readonly IReportQuery _query;

    public GetPresentStatusUnitWiseReportHandler(IReportQuery query)
    {
        _query = query;
    }

    public async Task<PresentStatusUnitWiseReportResponse> Handle(
        GetPresentStatusUnitWiseReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetPresentStatusUnitWiseReportAsync(request.Request, cancellationToken);
    }
}
