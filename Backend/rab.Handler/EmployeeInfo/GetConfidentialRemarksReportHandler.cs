using System.Collections.Generic;
using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetConfidentialRemarksReportHandler
    : IRequestHandler<GetConfidentialRemarksReportRequest, ScopedReportResult<Dictionary<string, object>>>
{
    private readonly IReportQuery _query;

    public GetConfidentialRemarksReportHandler(IReportQuery query) { _query = query; }

    public async Task<ScopedReportResult<Dictionary<string, object>>> Handle(
        GetConfidentialRemarksReportRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetConfidentialRemarksReportAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}