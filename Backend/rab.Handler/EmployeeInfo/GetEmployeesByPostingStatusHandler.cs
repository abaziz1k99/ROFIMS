using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeesByPostingStatusHandler
    : IRequestHandler<GetEmployeesByPostingStatusRequest, List<EmployeeList>>
{
    private readonly ISupernumeraryListQuery _query;

    public GetEmployeesByPostingStatusHandler(ISupernumeraryListQuery query)
    {
        _query = query;
    }

    public async Task<List<EmployeeList>> Handle(
        GetEmployeesByPostingStatusRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetByPostingStatusAsync(
            request.PostingStatus,
            request.OrgIds,
            request.MemberTypeId,
            request.RankId,
            request.TradeId,
            cancellationToken);
    }
}
