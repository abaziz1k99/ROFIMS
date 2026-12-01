using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetSpecialQualificationReportHandler
    : IRequestHandler<GetSpecialQualificationReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetSpecialQualificationReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetSpecialQualificationReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetSpecialQualificationReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
