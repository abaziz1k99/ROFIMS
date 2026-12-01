using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DynamicSearch;
using rab.Models;

namespace Handler.DynamicSearch;

public class DynamicSearchEmployeesHandler
    : IRequestHandler<DynamicSearchEmployees, (List<DynamicSearchEmployeeView> Items, int TotalCount, bool OrgScopeRestricted)>
{
    private readonly IDynamicSearchQuery _query;

    public DynamicSearchEmployeesHandler(IDynamicSearchQuery query)
    {
        _query = query;
    }

    public async Task<(List<DynamicSearchEmployeeView> Items, int TotalCount, bool OrgScopeRestricted)> Handle(
        DynamicSearchEmployees request,
        CancellationToken cancellationToken)
    {
        return await _query.SearchEmployeesAsync(request.Request, request.CurrentUserId, cancellationToken);
    }
}
