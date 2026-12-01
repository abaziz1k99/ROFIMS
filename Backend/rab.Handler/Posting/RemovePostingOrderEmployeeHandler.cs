using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;
using ViewModels;
using CommonCodeModel = rab.Models.CommonCode;

namespace Handler.Posting;

public class RemovePostingOrderEmployeeHandler
    : IRequestHandler<RemovePostingOrderEmployeeRequest, ResultViewModel>
{
    private readonly Entity _db;

    public RemovePostingOrderEmployeeHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(
        RemovePostingOrderEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Validate PostingOrderMaster exists
        var master = await _db.PostingOrderMaster
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.PostingOrderMasterId && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Posting Order not found." };

        // Once the posting order is approved, members can no longer be removed.
        // Cancel the member's joining from the Pending Posting Joining page instead
        // (sets PostingOrderDetail.JoinStatus = Cancel).
        if (master.ApprovalStatus == ApprovalStatus.Approve)
            return new ResultViewModel
            {
                StatusCode = 400,
                Description = "Cannot remove — the posting order is approved. Cancel the member's joining from the Pending Posting Joining page instead."
            };

        // 2. Find the member's PostingOrderDetail row — it carries the member's SOURCE notesheet
        //    (split / merge: an order can hold members of several notesheets).
        var pod = await _db.PostingOrderDetail
            .FirstOrDefaultAsync(d => d.PostingOrderMasterId == request.PostingOrderMasterId
                                   && d.EmployeeId == request.EmployeeId
                                   && !d.IsDeleted, cancellationToken);
        if (pod == null)
            return new ResultViewModel { StatusCode = 404, Description = "Employee not found in posting order." };

        var sourceNoteSheetId = pod.NoteSheetId ?? master.NoteSheetId;

        // Lookup the source NoteSheetInfo → DraftPostingMasterId, NoteSheetNo. The source
        // notesheet's draft wins; the frontend's DraftPostingMasterId is only a fallback.
        var noteSheet = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(n => n.NoteSheetId == sourceNoteSheetId)
            .Select(n => new { n.DraftPostingMasterId, n.NoteSheetNo })
            .FirstOrDefaultAsync(cancellationToken);

        var draftMasterId = noteSheet?.DraftPostingMasterId ?? request.DraftPostingMasterId;

        // 3. Block removal if employee has already been received (joined new unit)
        if (draftMasterId.HasValue)
        {
            var postingReceive = await _db.PostingReceive
                .FirstOrDefaultAsync(pr => pr.DraftPostingMasterId == draftMasterId.Value
                                        && pr.EmployeeId == request.EmployeeId, cancellationToken);

            if (postingReceive != null && postingReceive.ReceiveStatus == PostingReceiveStatus.Received)
                return new ResultViewModel { StatusCode = 400, Description = "Cannot remove — employee has already received the posting order and joined." };

            // Clean up pending PostingReceive record (employee is being removed from the order)
            if (postingReceive != null)
                _db.PostingReceive.Remove(postingReceive);
        }

        // 4. Soft-delete the PostingOrderDetail row (found in step 2).
        // Removing a member from an UNAPPROVED posting order: mark the line with a full
        // Cancel status and soft-delete it so it drops off the posting-order details/preview
        // (vw_NewPostingOrderWithEmployees filters IsDeleted = 0). The member is intentionally
        // KEPT in the note-sheet/draft (DraftPostingDetail is NOT touched — see step 6/7).
        var now = DateTimeOffset.UtcNow;
        pod.JoinStatus    = PostingJoinStatus.Cancel;
        pod.CancelledBy   = request.RemovedBy ?? "system";
        pod.CancelledDate = now;
        pod.IsDeleted     = true;
        pod.UpdatedDate   = now;
        var noteSheetNo = noteSheet?.NoteSheetNo;
        var isInter = (request.PostingType ?? master.PostingType) == PostingType.InterPosting;
        var removedBy = request.RemovedBy ?? "system";

        // 5. Resolve notesheet status for removal history
        var noteSheetStatus = await ResolveNoteSheetStatusAsync(sourceNoteSheetId, cancellationToken);

        // 6. Log removal history only. The member stays in the note-sheet/draft —
        //    removal from the posting order must NEVER remove them from the
        //    DraftPostingDetail / DraftInterPostingDetail (note-sheet source).
        if (draftMasterId.HasValue && draftMasterId.Value > 0)
        {
            if (isInter)
            {
                var draftDetail = await _db.DraftInterPostingDetail
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.DraftInterPostingMasterId == draftMasterId.Value
                                           && d.EmployeeId == request.EmployeeId, cancellationToken);
                if (draftDetail != null)
                    await LogRemovalHistoryAsync(draftMasterId.Value, true,
                        request.EmployeeId,
                        draftDetail.TransferRabUnitId, draftDetail.Remarks,
                        sourceNoteSheetId, noteSheetNo, noteSheetStatus,
                        request.PostingOrderMasterId, master.PostingOrderNo, master.ApprovalStatus,
                        removedBy, cancellationToken);
            }
            else
            {
                var draftDetail = await _db.DraftPostingDetail
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.DraftPostingMasterId == draftMasterId.Value
                                           && d.EmployeeId == request.EmployeeId, cancellationToken);
                if (draftDetail != null)
                    await LogRemovalHistoryAsync(draftMasterId.Value, false,
                        request.EmployeeId,
                        draftDetail.TransferRabUnitId, draftDetail.Remarks,
                        sourceNoteSheetId, noteSheetNo, noteSheetStatus,
                        request.PostingOrderMasterId, master.PostingOrderNo, master.ApprovalStatus,
                        removedBy, cancellationToken);
            }
        }

        // 7. Reset the employee's posting status — they drop out of the posting order.
        //    New Posting → back to the supernumerary pool; Inter Posting (force order)
        //    → presently serving. Either way clear IsSendingNotesheetStatus.
        //    (The member still stays in the note-sheet/draft — DraftPostingDetail untouched.)
        var emp = await _db.EmployeeInfo
            .FirstOrDefaultAsync(e => e.EmployeeID == request.EmployeeId, cancellationToken);
        if (emp != null)
        {
            emp.PostingStatus = isInter
                ? rab.Models.PostingStatus.Servings
                : rab.Models.PostingStatus.Supernumerary;
            emp.IsSendingNotesheetStatus = null;
            emp.LastUpdatedBy = removedBy;
            emp.Lastupdate = now;
        }

        // 8. If this was the LAST remaining member, cancel the whole posting order
        //    (master ApprovalStatus = cancel). Orders that still have other members stay pending.
        var remainingMembers = await _db.PostingOrderDetail
            .CountAsync(d => d.PostingOrderMasterId == request.PostingOrderMasterId
                          && d.EmployeeId != request.EmployeeId
                          && !d.IsDeleted, cancellationToken);
        if (remainingMembers == 0)
        {
            var masterToCancel = await _db.PostingOrderMaster
                .FirstOrDefaultAsync(m => m.Id == request.PostingOrderMasterId, cancellationToken);
            if (masterToCancel != null)
            {
                masterToCancel.ApprovalStatus = ApprovalStatus.Cancel;
                masterToCancel.CancelReason   = "All members removed from posting order before approval.";
                masterToCancel.ApprovalDate   = now;
            }
        }

        // 9. Save all changes atomically
        await _db.SaveChangesAsync(cancellationToken);

        return new ResultViewModel { StatusCode = 200, Description = "Employee removed from posting order." };
    }

    // ── Helpers (same pattern as RemoveDraftPostingDetailsHandler) ──────────

    private async Task LogRemovalHistoryAsync(
        int draftPostingMasterId, bool isInter,
        int employeeId,
        int? transferRabUnitId, string remarks,
        int noteSheetId, string noteSheetNo, string noteSheetStatus,
        int postingOrderMasterId, string postingOrderNo, string postingOrderApprovalStatus,
        string removedBy, CancellationToken ct)
    {
        var unitHierarchies = await ResolveUnitHierarchiesAsync(
            new[] { transferRabUnitId }, ct);

        var (unitName, wingName, branchName, sectionName) = transferRabUnitId.HasValue
            ? unitHierarchies.GetValueOrDefault(transferRabUnitId.Value)
            : default;

        string draftPostingNo = isInter
            ? await _db.DraftInterPostingMaster
                .Where(m => m.Id == draftPostingMasterId)
                .Select(m => m.DraftInterPostingNo)
                .FirstOrDefaultAsync(ct)
            : await _db.DraftPostingMaster
                .Where(m => m.Id == draftPostingMasterId)
                .Select(m => m.DraftPostingNo)
                .FirstOrDefaultAsync(ct);

        _db.PostingMemberRemovalHistory.Add(new PostingMemberRemovalHistory
        {
            DraftPostingMasterId        = draftPostingMasterId,
            IsInterPosting              = isInter,
            DraftPostingNo              = draftPostingNo,
            EmployeeId                  = employeeId,
            OriginalTransferRabUnitId   = transferRabUnitId,
            OriginalTransferRabUnitName = unitName,
            OriginalTransferWingName    = wingName,
            OriginalTransferBranchName  = branchName,
            OriginalTransferSectionName = sectionName,
            OriginalRemarks             = remarks,
            NoteSheetId                 = noteSheetId,
            NoteSheetNo                 = noteSheetNo,
            NoteSheetStatusAtRemoval    = noteSheetStatus,
            PostingOrderMasterId        = postingOrderMasterId,
            PostingOrderNo              = postingOrderNo,
            PostingOrderApprovalStatusAtRemoval = postingOrderApprovalStatus,
            CreatedBy                   = removedBy,
            CreatedDate                 = DateTimeOffset.UtcNow
        });
    }

    private async Task<string> ResolveNoteSheetStatusAsync(int noteSheetId, CancellationToken ct)
    {
        var ns = await _db.NoteSheetInfo
            .Where(n => n.NoteSheetId == noteSheetId)
            .Select(n => new { n.CurrentStatus, n.FinalApprovalStatus })
            .FirstOrDefaultAsync(ct);

        if (ns == null)
            return "Draft";

        return (ns.CurrentStatus, ns.FinalApprovalStatus) switch
        {
            ("draft",          _)         => "Draft",
            ("initiator",      _)         => "Pending - Initiator",
            ("recommender",    _)         => "Pending - Recommender",
            ("final_approval", "approve") => "Approved",
            ("final_approval", "cancel")  => "Declined",
            ("final_approval", _)         => "Pending - Final Approval",
            ("cancel",         _)         => "Declined",
            _                            => ns.CurrentStatus ?? "Draft"
        };
    }

    private async Task<Dictionary<int, (string unitName, string wingName, string branchName, string sectionName)>>
        ResolveUnitHierarchiesAsync(IEnumerable<int?> unitIds, CancellationToken ct)
    {
        var result = new Dictionary<int, (string, string, string, string)>();
        var distinctIds = unitIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (distinctIds.Count == 0)
            return result;

        var allCodes = new Dictionary<int, CommonCodeModel>();
        var toLoad = new HashSet<int>(distinctIds);

        while (toLoad.Count > 0)
        {
            var batch = await _db.CommonCode
                .Where(c => toLoad.Contains(c.CodeId))
                .ToListAsync(ct);

            var nextLoad = new HashSet<int>();
            foreach (var code in batch)
            {
                allCodes[code.CodeId] = code;
                if (code.ParentCodeId.HasValue && !allCodes.ContainsKey(code.ParentCodeId.Value))
                    nextLoad.Add(code.ParentCodeId.Value);
            }
            toLoad = nextLoad;
        }

        foreach (var startId in distinctIds)
        {
            string unitName = null, wingName = null, branchName = null, sectionName = null;
            var currentId = (int?)startId;
            var visited = new HashSet<int>();
            while (currentId.HasValue && allCodes.TryGetValue(currentId.Value, out var code) && visited.Add(currentId.Value))
            {
                var type = code.CodeType?.ToLowerInvariant() ?? "";
                if (currentId == startId) unitName = code.CodeValueEN;
                if (type.Contains("wing")) wingName = code.CodeValueEN;
                else if (type.Contains("branch")) branchName = code.CodeValueEN;
                else if (type.Contains("section")) sectionName = code.CodeValueEN;
                currentId = code.ParentCodeId;
            }
            result[startId] = (unitName, wingName, branchName, sectionName);
        }

        return result;
    }
}
