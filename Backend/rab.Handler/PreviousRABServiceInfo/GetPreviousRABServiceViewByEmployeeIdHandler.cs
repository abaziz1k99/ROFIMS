using Interfaces;
using MediatR;
using Queries.PreviousRABServiceInfo;
using rab.Models;

namespace Handler.PreviousRABServiceInfo;

public class GetPreviousRABServiceViewByEmployeeIdHandler : IRequestHandler<GetPreviousRABServiceViewByEmployeeId, List<VwPreviousRABServiceInfo>>
{
    private readonly IPreviousRABServiceViewQuery _viewQuery;

    public GetPreviousRABServiceViewByEmployeeIdHandler(IPreviousRABServiceViewQuery viewQuery)
    {
        _viewQuery = viewQuery;
    }

    public async Task<List<VwPreviousRABServiceInfo>> Handle(GetPreviousRABServiceViewByEmployeeId request, CancellationToken cancellationToken)
    {
        return await _viewQuery.GetByEmployeeIdAsync(request.EmployeeID, cancellationToken);
    }
}
