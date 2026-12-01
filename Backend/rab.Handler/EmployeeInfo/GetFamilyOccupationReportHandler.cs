using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetFamilyOccupationReportHandler
    : IRequestHandler<GetFamilyOccupationReportRequest, ScopedReportResult<FamilyOccupationReportRow>>
{
    private readonly IReportQuery _query;

    public GetFamilyOccupationReportHandler(IReportQuery query)
    {
        _query = query;
    }

    public async Task<ScopedReportResult<FamilyOccupationReportRow>> Handle(
        GetFamilyOccupationReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetFamilyOccupationReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
