using Interfaces;
using MediatR;
using Queries.LeaveInfo;
using rab.Models;

namespace Handler.LeaveInfo;

public class GetLeaveInfoByEmployeeViewAndYearHandler : IRequestHandler<GetLeaveInfoByEmployeeViewAndYear, List<LeaveInfoByEmployeeView>>
{
    private readonly ILeaveInfoByEmployeeViewQuery _query;

    public GetLeaveInfoByEmployeeViewAndYearHandler(ILeaveInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<LeaveInfoByEmployeeView>> Handle(GetLeaveInfoByEmployeeViewAndYear request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAndYearAsync(request.EmployeeId, request.Year, cancellationToken);
}
