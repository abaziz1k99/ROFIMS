using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetPersonalQualificationReportHandler
    : IRequestHandler<GetPersonalQualificationReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetPersonalQualificationReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetPersonalQualificationReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetPersonalQualificationReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
