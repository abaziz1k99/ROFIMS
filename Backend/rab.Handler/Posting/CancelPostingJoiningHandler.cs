using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

/// <summary>
/// Cancels a member's joining on an approved posting order by setting
/// PostingOrderDetail.JoinStatus = Cancel (+ cancel reason/by/date). The member is
/// left on the order (no soft-delete) but drops out of vw_PendingPostingJoining,
/// which excludes cancelled rows. The employee is taken out of the posting flow:
/// New Posting → Supernumerary, Inter Posting → Servings, and IsSendingNotesheetStatus
/// is cleared. Already-received members cannot be cancelled.
/// </summary>
public class CancelPostingJoiningHandler
    : IRequestHandler<CancelPostingJoiningRequest, ResultViewModel>
{
    private readonly Entity _db;

    public CancelPostingJoiningHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(
        CancelPostingJoiningRequest request,
        CancellationToken cancellationToken)
    {
        // 1. Validate the posting order exists and is approved.
        var master = await _db.PostingOrderMaster
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.PostingOrderMasterId && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Posting Order not found." };

        if (master.ApprovalStatus != ApprovalStatus.Approve)
            return new ResultViewModel { StatusCode = 400, Description = "Only an approved posting order's joining can be cancelled." };

        // 2. The member's posting-order line carries the SOURCE notesheet (split / merge: an
        //    order can hold members of several notesheets, each with its own draft).
        var pod = await _db.PostingOrderDetail
            .FirstOrDefaultAsync(d => d.PostingOrderMasterId == request.PostingOrderMasterId
                                   && d.EmployeeId == request.EmployeeId
                                   && !d.IsDeleted, cancellationToken);
        if (pod == null)
            return new ResultViewModel { StatusCode = 404, Description = "Member not found in posting order." };

        // Block cancel if the member has already joined (received).
        var sourceNoteSheetId = pod.NoteSheetId ?? master.NoteSheetId;
        var ns = await _db.NoteSheetInfo
            .Where(n => n.NoteSheetId == sourceNoteSheetId)
            .Select(n => new { n.DraftPostingMasterId, n.NoteSheetType })
            .FirstOrDefaultAsync(cancellationToken);

        var draftMasterId = ns?.DraftPostingMasterId;
        var isInter = ns?.NoteSheetType == NoteSheetType.InterPosting;

        if (draftMasterId.HasValue)
        {
            var alreadyReceived = await _db.PostingReceive.AnyAsync(
                pr => pr.DraftPostingMasterId == draftMasterId.Value
                   && pr.EmployeeId == request.EmployeeId
                   && pr.ReceiveStatus == PostingReceiveStatus.Received,
                cancellationToken);
            if (alreadyReceived)
                return new ResultViewModel { StatusCode = 400, Description = "Cannot cancel — the member has already joined the new unit." };
        }

        // 3. Set JoinStatus = Cancel on the posting-order line.
        if (pod.JoinStatus == PostingJoinStatus.Cancel)
            return new ResultViewModel { StatusCode = 200, Description = "Joining is already cancelled." };

        var now = DateTimeOffset.UtcNow;
        pod.JoinStatus    = PostingJoinStatus.Cancel;
        pod.CancelReason  = string.IsNullOrWhiteSpace(request.Remarks) ? null : request.Remarks.Trim();
        pod.CancelledBy   = request.CancelledBy;
        pod.CancelledDate = now;
        pod.UpdatedDate   = now;

        // 4. Cancelling drops the member out of the posting flow — reset their status.
        //    New Posting → back to the supernumerary pool; Inter Posting (force order)
        //    → presently serving. Either way clear IsSendingNotesheetStatus.
        var emp = await _db.EmployeeInfo
            .FirstOrDefaultAsync(e => e.EmployeeID == request.EmployeeId, cancellationToken);
        if (emp != null)
        {
            emp.PostingStatus = isInter
                ? rab.Models.PostingStatus.Servings
                : rab.Models.PostingStatus.Supernumerary;
            emp.IsSendingNotesheetStatus = null;
            emp.LastUpdatedBy = request.CancelledBy;
            emp.Lastupdate = now;
        }

        await _db.SaveChangesAsync(cancellationToken);

        return new ResultViewModel { StatusCode = 200, Description = "Joining cancelled." };
    }
}
