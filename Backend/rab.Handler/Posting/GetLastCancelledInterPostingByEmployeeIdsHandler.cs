using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class GetLastCancelledInterPostingByEmployeeIdsHandler
    : IRequestHandler<GetLastCancelledInterPostingByEmployeeIdsRequest, List<CancelledInterPostingInfoVm>>
{
    private readonly Entity _db;

    public GetLastCancelledInterPostingByEmployeeIdsHandler(Entity db) => _db = db;

    public async Task<List<CancelledInterPostingInfoVm>> Handle(
        GetLastCancelledInterPostingByEmployeeIdsRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeIds == null || request.EmployeeIds.Count == 0)
            return new List<CancelledInterPostingInfoVm>();

        var distinctIds = request.EmployeeIds.Distinct().ToList();

        // Walk the employee's posting order lines newest-first and find the first
        // CONCLUDED one (Cancel or Received) — skipping the active/Pending current
        // posting that this note-sheet itself is generating. Show the note only when
        // that concluded line is a cancel-join (if the previous posting was actually
        // joined/Received, no note).
        var rows = await (
            from pod in _db.PostingOrderDetail
            join pom in _db.PostingOrderMaster on pod.PostingOrderMasterId equals pom.Id
            where !pom.IsDeleted
               && pom.PostingType == request.PostingType
               && distinctIds.Contains(pod.EmployeeId)
            select new
            {
                pod.EmployeeId,
                pod.JoinStatus,
                pod.IsDeleted,
                pom.PostingOrderNo,
                pom.PostingOrderDate,
                MasterId = pom.Id,
                DetailId = pod.Id
            }
        ).ToListAsync(cancellationToken);

        return rows
            .OrderByDescending(r => r.PostingOrderDate)
            .ThenByDescending(r => r.MasterId)
            .ThenByDescending(r => r.DetailId)
            .GroupBy(r => r.EmployeeId)
            // first concluded line (Cancel/Received); Pending/active lines are skipped
            .Select(g => g.FirstOrDefault(r => r.JoinStatus == PostingJoinStatus.Cancel
                                            || r.JoinStatus == PostingJoinStatus.Received))
            .Where(r => r != null && r.JoinStatus == PostingJoinStatus.Cancel)
            .Select(r => new CancelledInterPostingInfoVm
            {
                EmployeeId = r.EmployeeId,
                PostingOrderMasterId = r.MasterId,
                PostingOrderNo = r.PostingOrderNo,
                PostingOrderDate = r.PostingOrderDate.ToString("dd-MM-yyyy")
            })
            .ToList();
    }
}
