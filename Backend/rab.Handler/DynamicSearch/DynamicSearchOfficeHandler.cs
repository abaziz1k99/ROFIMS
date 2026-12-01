using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.DynamicSearch;
using rab.Models;

namespace Handler.DynamicSearch;

public class DynamicSearchOfficeHandler
    : IRequestHandler<DynamicSearchOffice, (List<DynamicSearchOfficeView> Items, int TotalCount)>
{
    private readonly IDynamicSearchQuery _query;

    public DynamicSearchOfficeHandler(IDynamicSearchQuery query)
    {
        _query = query;
    }

    public async Task<(List<DynamicSearchOfficeView> Items, int TotalCount)> Handle(
        DynamicSearchOffice request,
        CancellationToken cancellationToken)
    {
        return await _query.SearchOfficeAsync(request.Request, cancellationToken);
    }
}
