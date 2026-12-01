using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetProfessionalQualificationReportHandler
    : IRequestHandler<GetProfessionalQualificationReportRequest, ScopedReportResult<GenericReportRow>>
{
    private readonly IReportQuery _query;

    public GetProfessionalQualificationReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<GenericReportRow>> Handle(
        GetProfessionalQualificationReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetProfessionalQualificationReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
