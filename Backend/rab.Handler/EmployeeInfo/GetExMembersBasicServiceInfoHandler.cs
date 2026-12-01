using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetExMembersBasicServiceInfoHandler
    : IRequestHandler<GetExMembersBasicServiceInfo, List<EmployeeServiceOverview>>
{
    private readonly IExMemberServiceOverviewQuery _query;

    public GetExMembersBasicServiceInfoHandler(IExMemberServiceOverviewQuery query)
    {
        _query = query;
    }

    public async Task<List<EmployeeServiceOverview>> Handle(
        GetExMembersBasicServiceInfo request,
        CancellationToken cancellationToken)
    {
        return await _query.GetExMembersAsync(cancellationToken);
    }
}
