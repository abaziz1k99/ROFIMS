using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeesByPostingStatusPaginatedHandler
    : IRequestHandler<GetEmployeesByPostingStatusPaginatedRequest, (List<EmployeeList> Items, int TotalCount)>
{
    private readonly ISupernumeraryListQuery _query;

    public GetEmployeesByPostingStatusPaginatedHandler(ISupernumeraryListQuery query)
    {
        _query = query;
    }

    public async Task<(List<EmployeeList> Items, int TotalCount)> Handle(
        GetEmployeesByPostingStatusPaginatedRequest request,
        CancellationToken cancellationToken)
    {
        var pg = request.Pagination;
        return await _query.GetByPostingStatusPaginatedAsync(
            request.PostingStatus,
            pg.page_no,
            pg.row_per_page,
            request.OrgIds,
            request.MemberTypeId,
            request.RankId,
            request.TradeId,
            request.ServiceId,
            request.RabId,
            request.NameEnglish,
            request.CorpsId,
            request.PermanentDistrictType,
            request.WifePermanentDistrictType,
            cancellationToken);
    }
}
