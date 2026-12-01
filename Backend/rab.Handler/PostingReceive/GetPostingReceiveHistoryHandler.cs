using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.PostingReceive;
using rab.Models;
using rab.Model.Enums;

namespace Handler.PostingReceive;

public class GetPostingReceiveHistoryHandler : IRequestHandler<GetPostingReceiveHistoryRequest, List<VwPostingReceiveWithEmployees>>
{
    private readonly Entity _db;

    public GetPostingReceiveHistoryHandler(Entity db) => _db = db;

    public async Task<List<VwPostingReceiveWithEmployees>> Handle(GetPostingReceiveHistoryRequest request, CancellationToken cancellationToken)
    {
        var query = _db.VwPostingReceiveWithEmployees
            .AsNoTracking()
            .Where(v => v.ReceiveStatus == PostingReceiveStatus.Received);

        if (request.DraftPostingMasterId.HasValue)
            query = query.Where(v => v.DraftPostingMasterId == request.DraftPostingMasterId.Value);

        if (request.PostingOrderMasterId.HasValue)
            query = query.Where(v => v.PostingOrderMasterId == request.PostingOrderMasterId.Value);

        return await query
            .OrderByDescending(v => v.ReceivedDate)
            .ThenBy(v => v.RankSortOrder)
            .ToListAsync(cancellationToken);
    }
}
