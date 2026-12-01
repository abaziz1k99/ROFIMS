using Interfaces;
using MediatR;
using Queries.LeaveInfo;
using rab.Models;

namespace Handler.LeaveInfo;

public class GetLeaveInfoSummaryByEmployeeAndYearHandler : IRequestHandler<GetLeaveInfoSummaryByEmployeeAndYear, List<LeaveInfoSummaryItem>>
{
    private readonly ILeaveInfoByEmployeeViewQuery _query;

    public GetLeaveInfoSummaryByEmployeeAndYearHandler(ILeaveInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<LeaveInfoSummaryItem>> Handle(GetLeaveInfoSummaryByEmployeeAndYear request, CancellationToken cancellationToken)
        => await _query.GetSummaryByEmployeeAndYearAsync(request.EmployeeId, request.Year, cancellationToken);
}
