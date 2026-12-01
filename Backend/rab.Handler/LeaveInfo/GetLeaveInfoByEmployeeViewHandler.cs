using Interfaces;
using MediatR;
using Queries.LeaveInfo;
using rab.Models;

namespace Handler.LeaveInfo;

public class GetLeaveInfoByEmployeeViewHandler : IRequestHandler<GetLeaveInfoByEmployeeView, List<LeaveInfoByEmployeeView>>
{
    private readonly ILeaveInfoByEmployeeViewQuery _query;

    public GetLeaveInfoByEmployeeViewHandler(ILeaveInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<LeaveInfoByEmployeeView>> Handle(GetLeaveInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
