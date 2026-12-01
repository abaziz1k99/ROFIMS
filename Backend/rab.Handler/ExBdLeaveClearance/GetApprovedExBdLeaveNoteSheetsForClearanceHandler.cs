using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.ExBdLeaveClearance;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.ExBdLeaveClearance;

public class GetApprovedExBdLeaveNoteSheetsForClearanceHandler
    : IRequestHandler<GetApprovedExBdLeaveNoteSheetsForClearanceRequest, List<ApprovedNoteSheetForPostingOrderDto>>
{
    private readonly Entity _db;

    public GetApprovedExBdLeaveNoteSheetsForClearanceHandler(Entity db) => _db = db;

    public async Task<List<ApprovedNoteSheetForPostingOrderDto>> Handle(
        GetApprovedExBdLeaveNoteSheetsForClearanceRequest request,
        CancellationToken cancellationToken)
    {
        // NoteSheet ids that already have an active (non-deleted, non-cancelled) Clearance
        var generatedNoteSheetIds = _db.ExBdLeaveClearance
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.ApprovalStatus != ApprovalStatus.Cancel)
            .Select(o => o.NoteSheetId);

        return await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(ns => ns.NoteSheetType == NoteSheetType.ExBDLeave
                && ns.CurrentStatus == NoteSheetCurrentStatus.FinalApproval
                && ns.FinalApprovalStatus == ApprovalStatus.Approve
                && !generatedNoteSheetIds.Contains(ns.NoteSheetId))
            .OrderByDescending(ns => ns.NoteSheetId)
            .Select(ns => new ApprovedNoteSheetForPostingOrderDto
            {
                NoteSheetId = ns.NoteSheetId,
                NoteSheetNo = ns.NoteSheetNo,
                NoteSheetDate = ns.NoteSheetDate,
                Subject = ns.Subject,
                NoteSheetType = ns.NoteSheetType,
                EmployeeTypeIds = ns.EmployeeTypeIds
            })
            .ToListAsync(cancellationToken);
    }
}
