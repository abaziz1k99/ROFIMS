using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetBloodGroupReportHandler
    : IRequestHandler<GetBloodGroupReportRequest, ScopedReportResult<BloodGroupReportRow>>
{
    private readonly IReportQuery _query;

    public GetBloodGroupReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<BloodGroupReportRow>> Handle(
        GetBloodGroupReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetBloodGroupReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
