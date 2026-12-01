using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using ViewModels;

namespace Handler.EmployeeInfo;

public class GetServingOrganogramCountsHandler : IRequestHandler<GetServingOrganogramCounts, List<OrganogramCountItem>>
{
    private readonly IEmployeeServiceOverviewQuery _query;

    public GetServingOrganogramCountsHandler(IEmployeeServiceOverviewQuery query)
    {
        _query = query;
    }

    public Task<List<OrganogramCountItem>> Handle(GetServingOrganogramCounts request, CancellationToken cancellationToken)
    {
        return _query.GetServingOrganogramCountsAsync(cancellationToken);
    }
}
