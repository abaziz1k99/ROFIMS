using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetServingMembersBasicServiceInfoHandler
    : IRequestHandler<GetServingMembersBasicServiceInfo, List<EmployeeServiceOverview>>
{
    private readonly IEmployeeServiceOverviewQuery _query;

    public GetServingMembersBasicServiceInfoHandler(IEmployeeServiceOverviewQuery query)
    {
        _query = query;
    }

    public async Task<List<EmployeeServiceOverview>> Handle(
        GetServingMembersBasicServiceInfo request,
        CancellationToken cancellationToken)
    {
        return await _query.GetServingMembersAsync(cancellationToken);
    }
}
