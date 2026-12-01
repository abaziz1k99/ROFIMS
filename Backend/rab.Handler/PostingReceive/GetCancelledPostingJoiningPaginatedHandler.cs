using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.PostingReceive;
using rab.Models;

namespace Handler.PostingReceive;

public class GetCancelledPostingJoiningPaginatedHandler
    : IRequestHandler<GetCancelledPostingJoiningPaginatedRequest, (List<VwPendingPostingJoining> Items, int TotalCount)>
{
    private readonly Entity _db;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetCancelledPostingJoiningPaginatedHandler(
        Entity db,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _db = db;
        _rabAccessQuery = rabAccessQuery;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<(List<VwPendingPostingJoining> Items, int TotalCount)> Handle(
        GetCancelledPostingJoiningPaginatedRequest request,
        CancellationToken cancellationToken)
    {
        // Reuse the exact scoping/ordering of the pending list, restricted to cancelled rows.
        var query = await GetPendingPostingJoiningHandler.BuildScopedQueryAsync(
            _db, _rabAccessQuery, _memberTypeAccessQuery,
            request.PostingType, request.CurrentUserId, onlyCancelled: true, cancellationToken);

        var totalCount = await query.CountAsync(cancellationToken);

        var pg = request.Pagination ?? new ViewModels.Pagination();
        var page = pg.page_no < 1 ? 1 : pg.page_no;
        var size = pg.row_per_page < 1 ? 20 : pg.row_per_page;

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
