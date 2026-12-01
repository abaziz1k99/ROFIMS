using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetMemberTypeServingReportHandler
    : IRequestHandler<GetMemberTypeServingReportRequest, ScopedReportResult<MemberTypeServingReportRow>>
{
    private readonly IReportQuery _query;

    public GetMemberTypeServingReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<MemberTypeServingReportRow>> Handle(
        GetMemberTypeServingReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetMemberTypeServingReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
