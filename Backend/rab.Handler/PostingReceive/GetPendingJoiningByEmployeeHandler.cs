using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.PostingReceive;
using rab.Model.Enums;
using rab.Models;

namespace Handler.PostingReceive;

/// <summary>
/// Single-employee lookup over vw_PendingPostingJoining: active pending rows
/// (approved, not cancelled) for the Movement form's search-time check. No
/// org/member-type scoping — this is a point lookup for a member the caller
/// has already located via employee search, not a browsable list.
/// </summary>
public class GetPendingJoiningByEmployeeHandler
    : IRequestHandler<GetPendingJoiningByEmployeeRequest, List<VwPendingPostingJoining>>
{
    private readonly Entity _db;

    public GetPendingJoiningByEmployeeHandler(Entity db) => _db = db;

    public async Task<List<VwPendingPostingJoining>> Handle(
        GetPendingJoiningByEmployeeRequest request, CancellationToken cancellationToken)
    {
        return await _db.VwPendingPostingJoining
            .AsNoTracking()
            .Where(v => v.EmployeeId == request.EmployeeId
                     && v.ApprovalStatus == ApprovalStatus.Approve
                     && (v.JoinStatus == null || v.JoinStatus != PostingJoinStatus.Cancel))
            .OrderByDescending(v => v.PostingOrderDate)
            .ToListAsync(cancellationToken);
    }
}
