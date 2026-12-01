using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class AddPostingOrderEmployeeHandler : IRequestHandler<AddPostingOrderEmployeeRequest, ResultViewModel>
{
    private readonly Entity _db;

    public AddPostingOrderEmployeeHandler(Entity db) => _db = db;

    public async Task<ResultViewModel> Handle(AddPostingOrderEmployeeRequest request, CancellationToken cancellationToken)
    {
        var master = await _db.PostingOrderMaster
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.PostingOrderMasterId && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Posting Order not found." };

        if (master.ApprovalStatus == ApprovalStatus.Approve || master.ApprovalStatus == ApprovalStatus.Cancel)
            return new ResultViewModel { StatusCode = 409, Description = "Approved or cancelled orders cannot have members added." };

        var alreadyExists = await _db.PostingOrderDetail
            .AnyAsync(d => d.PostingOrderMasterId == request.PostingOrderMasterId
                        && d.EmployeeId == request.EmployeeId
                        && !d.IsDeleted, cancellationToken);
        if (alreadyExists)
            return new ResultViewModel { StatusCode = 400, Description = "Employee is already in this posting order." };

        var now     = DateTimeOffset.UtcNow;
        var addedBy = request.AddedBy ?? "system";

        // Upsert DraftPostingDetail / DraftInterPostingDetail.
        // Use DraftPostingMasterId from frontend; fall back to NoteSheetInfo lookup if not provided.
        var draftMasterId = request.DraftPostingMasterId;
        if (!draftMasterId.HasValue || draftMasterId.Value <= 0)
        {
            draftMasterId = await _db.NoteSheetInfo
                .Where(n => n.NoteSheetId == master.NoteSheetId)
                .Select(n => n.DraftPostingMasterId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // Split / merge: the new line's source notesheet is the order's notesheet whose draft the
        // member is added to (a merged order has several); default = the order's primary notesheet.
        var sourceNoteSheetIds = await _db.PostingOrderDetail
            .Where(d => d.PostingOrderMasterId == request.PostingOrderMasterId && d.NoteSheetId != null)
            .Select(d => d.NoteSheetId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
        sourceNoteSheetIds.Add(master.NoteSheetId);
        var sourceNoteSheetId = master.NoteSheetId;
        if (draftMasterId.HasValue && draftMasterId.Value > 0)
        {
            var match = await _db.NoteSheetInfo
                .Where(n => sourceNoteSheetIds.Contains(n.NoteSheetId) && n.DraftPostingMasterId == draftMasterId.Value)
                .OrderBy(n => n.NoteSheetId == master.NoteSheetId ? 0 : 1)
                .Select(n => (int?)n.NoteSheetId)
                .FirstOrDefaultAsync(cancellationToken);
            if (match.HasValue) sourceNoteSheetId = match.Value;
        }

        // A notesheet member can be on only one active posting order line.
        var inOtherOrder = await _db.PostingOrderDetail
            .AnyAsync(d => !d.IsDeleted
                        && d.EmployeeId == request.EmployeeId
                        && d.NoteSheetId == sourceNoteSheetId
                        && _db.PostingOrderMaster.Any(m => m.Id == d.PostingOrderMasterId && !m.IsDeleted), cancellationToken);
        if (inOtherOrder)
            return new ResultViewModel { StatusCode = 400, Description = "Employee is already in another posting order for this notesheet." };

        _db.PostingOrderDetail.Add(new PostingOrderDetail
        {
            PostingOrderMasterId = request.PostingOrderMasterId,
            NoteSheetId          = sourceNoteSheetId,
            EmployeeId           = request.EmployeeId,
            JoinStatus           = PostingJoinStatus.Pending,
            AddedBy              = addedBy,
            InsertDate           = now
        });

        var isInter = (request.PostingType ?? master.PostingType) == PostingType.InterPosting;

        if (draftMasterId.HasValue && draftMasterId.Value > 0)
        {
            if (isInter)
            {
                var existing = await _db.DraftInterPostingDetail
                    .FirstOrDefaultAsync(d => d.DraftInterPostingMasterId == draftMasterId.Value
                                           && d.EmployeeId == request.EmployeeId, cancellationToken);
                if (existing != null)
                {
                    existing.TransferRabUnitId = request.TransferRabUnitId;
                    existing.Remarks           = request.Remarks;
                }
                else
                {
                    var interEmployee = await _db.EmployeeInfo.AsNoTracking()
                        .FirstOrDefaultAsync(e => e.EmployeeID == request.EmployeeId, cancellationToken);
                    _db.DraftInterPostingDetail.Add(new DraftInterPostingDetail
                    {
                        DraftInterPostingMasterId = draftMasterId.Value,
                        EmployeeId                = request.EmployeeId,
                        TransferRabUnitId         = request.TransferRabUnitId,
                        Remarks                   = request.Remarks,
                        InterPostingRemark        = interEmployee?.InterPostingRemark,
                        InterPostingRemarkType    = interEmployee?.InterPostingRemarkType,
                        InterPostingRemarkCapturedAt = now,
                        IsSendingNotesheetStatus  = "draftInterPosting",
                        CreatedBy                 = addedBy,
                        CreatedDate               = now
                    });
                }
            }
            else
            {
                var existing = await _db.DraftPostingDetail
                    .FirstOrDefaultAsync(d => d.DraftPostingMasterId == draftMasterId.Value
                                           && d.EmployeeId == request.EmployeeId, cancellationToken);
                if (existing != null)
                {
                    existing.TransferRabUnitId = request.TransferRabUnitId;
                    existing.Remarks           = request.Remarks;
                }
                else
                {
                    var sendingEmployee = await _db.EmployeeInfo.AsNoTracking()
                        .FirstOrDefaultAsync(e => e.EmployeeID == request.EmployeeId, cancellationToken);
                    _db.DraftPostingDetail.Add(new DraftPostingDetail
                    {
                        DraftPostingMasterId     = draftMasterId.Value,
                        EmployeeId               = request.EmployeeId,
                        TransferRabUnitId        = request.TransferRabUnitId,
                        Remarks                  = request.Remarks,
                        SendingRemark            = sendingEmployee?.SendingRemark,
                        SendingRemarkType        = sendingEmployee?.SendingRemarkType,
                        SendingRemarkCapturedAt  = now,
                        IsSendingNotesheetStatus = "draftPosting",
                        CreatedBy                = addedBy,
                        CreatedDate              = now
                    });
                }
            }
        }

        // NOTE: EmployeeInfo.PostingStatus is intentionally NOT set to PendingForJoining here.
        // Members enter "pending for joining" only when the posting order is APPROVED
        // (see PostingOrderService.ApprovePostingOrderAsync), not when added to the order.
        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Employee added to posting order." };
    }
}
