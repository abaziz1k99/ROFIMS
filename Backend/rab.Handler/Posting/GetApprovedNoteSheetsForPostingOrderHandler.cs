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

public class GetApprovedNoteSheetsForPostingOrderHandler
    : IRequestHandler<GetApprovedNoteSheetsForPostingOrderRequest, List<ApprovedNoteSheetForPostingOrderDto>>
{
    private readonly Entity _db;

    public GetApprovedNoteSheetsForPostingOrderHandler(Entity db) => _db = db;

    public async Task<List<ApprovedNoteSheetForPostingOrderDto>> Handle(
        GetApprovedNoteSheetsForPostingOrderRequest request,
        CancellationToken cancellationToken)
    {
        // Split / merge: a notesheet stays available while it has at least one REMAINING
        // member (in its draft, not yet on any posting order line for that notesheet).
        // Notesheets frozen at deploy (IsPostingOrderClosed — they already had an order
        // under the old one-order-per-notesheet rule) never come back.
        var candidates = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(ns => ns.NoteSheetType == request.NoteSheetType
                && !ns.IsDeleted
                && ns.CurrentStatus == NoteSheetCurrentStatus.FinalApproval
                && ns.FinalApprovalStatus == ApprovalStatus.Approve
                && !ns.IsPostingOrderClosed
                && ns.DraftPostingMasterId != null)
            .OrderByDescending(ns => ns.NoteSheetId)
            .Select(ns => new
            {
                ns.NoteSheetId,
                ns.NoteSheetNo,
                ns.NoteSheetDate,
                ns.Subject,
                ns.NoteSheetType,
                ns.EmployeeTypeIds,
                ns.TextType,
                ns.FinalApprovalApprovedDate,
                DraftPostingMasterId = ns.DraftPostingMasterId!.Value
            })
            .ToListAsync(cancellationToken);
        if (candidates.Count == 0) return new();

        var isInter = request.NoteSheetType == NoteSheetType.InterPosting;
        var draftMembers = await PostingOrderMemberUsage.GetDraftMembersAsync(
            _db, isInter, candidates.Select(c => c.DraftPostingMasterId).Distinct().ToList(), cancellationToken);
        var membersByDraft = draftMembers
            .GroupBy(m => m.DraftMasterId)
            .ToDictionary(g => g.Key, g => g.Select(m => m.EmployeeId).ToList());
        var used = await PostingOrderMemberUsage.GetUsedPairsAsync(
            _db, candidates.Select(c => c.NoteSheetId).ToList(), cancellationToken);

        return candidates
            .Select(c =>
            {
                var members = membersByDraft.TryGetValue(c.DraftPostingMasterId, out var m) ? m : new List<int>();
                return new ApprovedNoteSheetForPostingOrderDto
                {
                    NoteSheetId = c.NoteSheetId,
                    NoteSheetNo = c.NoteSheetNo,
                    NoteSheetDate = c.NoteSheetDate,
                    Subject = c.Subject,
                    NoteSheetType = c.NoteSheetType,
                    EmployeeTypeIds = c.EmployeeTypeIds,
                    TextType = c.TextType,
                    FinalApprovalApprovedDate = c.FinalApprovalApprovedDate,
                    TotalMembers = members.Count,
                    RemainingMembers = members.Count(empId => !used.Contains((c.NoteSheetId, empId)))
                };
            })
            .Where(dto => dto.RemainingMembers > 0)
            .ToList();
    }
}
