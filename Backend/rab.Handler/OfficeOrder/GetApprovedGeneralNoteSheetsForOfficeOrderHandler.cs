using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.OfficeOrder;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.OfficeOrder;

public class GetApprovedGeneralNoteSheetsForOfficeOrderHandler
    : IRequestHandler<GetApprovedGeneralNoteSheetsForOfficeOrderRequest, List<ApprovedNoteSheetForPostingOrderDto>>
{
    private readonly Entity _db;

    public GetApprovedGeneralNoteSheetsForOfficeOrderHandler(Entity db) => _db = db;

    public async Task<List<ApprovedNoteSheetForPostingOrderDto>> Handle(
        GetApprovedGeneralNoteSheetsForOfficeOrderRequest request,
        CancellationToken cancellationToken)
    {
        // NoteSheet ids that already have an active (non-deleted, non-cancelled) Office Order
        var generatedNoteSheetIds = _db.GeneralNotesheetOfficeOrder
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.ApprovalStatus != ApprovalStatus.Cancel && o.NoteSheetId != null)
            .Select(o => o.NoteSheetId.Value);

        return await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(ns => ns.NoteSheetType == NoteSheetType.General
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
