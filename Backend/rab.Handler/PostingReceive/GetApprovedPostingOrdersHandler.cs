using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.PostingReceive;
using rab.Models;
using rab.Model.Enums;

namespace Handler.PostingReceive;

public class GetApprovedPostingOrdersHandler : IRequestHandler<GetApprovedPostingOrdersRequest, List<VwPostingReceiveWithEmployees>>
{
    private readonly Entity _db;

    public GetApprovedPostingOrdersHandler(Entity db) => _db = db;

    public async Task<List<VwPostingReceiveWithEmployees>> Handle(GetApprovedPostingOrdersRequest request, CancellationToken cancellationToken)
    {
        // Auto-create PostingReceive records only for employees who have been
        // included in a generated Posting Order (PostingOrderMaster + PostingOrderDetail).
        // Employees that exist in DraftPostingDetail but were NOT selected during
        // posting-order-generate are excluded from the receive workflow.
        //
        // Split / merge: one order can hold members of several notesheets, so work per
        // (order, SOURCE notesheet) — the line's NoteSheetId, falling back to the order's
        // primary notesheet for rows written before the column existed.
        var orderLines = await (
            from pd in _db.PostingOrderDetail.AsNoTracking()
            join pom in _db.PostingOrderMaster.AsNoTracking()
                on pd.PostingOrderMasterId equals pom.Id
            join ns in _db.NoteSheetInfo.AsNoTracking()
                on (pd.NoteSheetId ?? pom.NoteSheetId) equals ns.NoteSheetId
            where !pd.IsDeleted
                && !pom.IsDeleted
                && ns.DraftPostingMasterId.HasValue
                && (ns.NoteSheetType == NoteSheetType.NewPosting || ns.NoteSheetType == NoteSheetType.InterPosting)
                && ns.FinalApprovalStatus == ApprovalStatus.Approve
            select new
            {
                ns.NoteSheetId,
                DraftPostingMasterId = ns.DraftPostingMasterId!.Value,
                pd.EmployeeId
            }
        ).ToListAsync(cancellationToken);

        var generatedOrders = orderLines
            .GroupBy(l => new { l.NoteSheetId, l.DraftPostingMasterId })
            .Select(g => new
            {
                g.Key.NoteSheetId,
                g.Key.DraftPostingMasterId,
                EmployeeIds = g.Select(l => l.EmployeeId).Distinct().ToList()
            })
            .ToList();

        foreach (var order in generatedOrders)
        {
            // Employees actually included in a posting order from this notesheet
            var orderEmployeeIds = order.EmployeeIds;

            if (orderEmployeeIds.Count == 0) continue;

            // Existing receive rows for this draft posting
            var existingEmployeeIds = await _db.PostingReceive
                .Where(pr => pr.DraftPostingMasterId == order.DraftPostingMasterId)
                .Select(pr => pr.EmployeeId)
                .ToListAsync(cancellationToken);

            var missingEmployeeIds = orderEmployeeIds.Except(existingEmployeeIds).ToList();
            if (missingEmployeeIds.Count == 0) continue;

            // Match to DraftPostingDetail for DraftPostingDetailId + TransferRabUnitId
            var draftDetails = await _db.DraftPostingDetail
                .AsNoTracking()
                .Where(d => d.DraftPostingMasterId == order.DraftPostingMasterId
                    && missingEmployeeIds.Contains(d.EmployeeId))
                .ToListAsync(cancellationToken);

            var now = DateTimeOffset.UtcNow;
            foreach (var detail in draftDetails)
            {
                _db.PostingReceive.Add(new rab.Models.PostingReceive
                {
                    DraftPostingMasterId = order.DraftPostingMasterId,
                    DraftPostingDetailId = detail.Id,
                    NoteSheetId = order.NoteSheetId,
                    EmployeeId = detail.EmployeeId,
                    TransferRabUnitId = detail.TransferRabUnitId,
                    ReceiveStatus = PostingReceiveStatus.Pending,
                    CreatedBy = "system",
                    CreatedDate = now
                });
            }

            if (draftDetails.Count > 0)
                await _db.SaveChangesAsync(cancellationToken);
        }

        return await _db.VwPostingReceiveWithEmployees
            .AsNoTracking()
            .OrderByDescending(v => v.DraftPostingDate)
            .ThenBy(v => v.RankSortOrder)
            .ToListAsync(cancellationToken);
    }
}
