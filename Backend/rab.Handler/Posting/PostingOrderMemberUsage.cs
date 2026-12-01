using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.Posting;

/// <summary>
/// Split / merge posting orders — which notesheet members are still "remaining".
/// A remaining member is in the notesheet's draft (DraftPostingDetail / DraftInterPostingDetail
/// for NoteSheetInfo.DraftPostingMasterId) and has NO PostingOrderDetail line for
/// (that notesheet, employee) under a non-deleted PostingOrderMaster. Removed (soft-deleted)
/// lines still count as used — a member removed from an order does not become remaining.
/// </summary>
internal static class PostingOrderMemberUsage
{
    /// <summary>(DraftMasterId, EmployeeId) for every member of the given drafts.</summary>
    public static async Task<List<(int DraftMasterId, int EmployeeId)>> GetDraftMembersAsync(
        Entity db, bool isInter, IReadOnlyCollection<int> draftMasterIds, CancellationToken ct)
    {
        if (draftMasterIds.Count == 0) return new();

        var rows = isInter
            ? await db.DraftInterPostingDetail.AsNoTracking()
                .Where(d => draftMasterIds.Contains(d.DraftInterPostingMasterId))
                .Select(d => new { DraftMasterId = d.DraftInterPostingMasterId, d.EmployeeId })
                .ToListAsync(ct)
            : await db.DraftPostingDetail.AsNoTracking()
                .Where(d => draftMasterIds.Contains(d.DraftPostingMasterId))
                .Select(d => new { DraftMasterId = d.DraftPostingMasterId, d.EmployeeId })
                .ToListAsync(ct);

        return rows.Select(r => (r.DraftMasterId, r.EmployeeId)).Distinct().ToList();
    }

    /// <summary>(NoteSheetId, EmployeeId) pairs already on a posting order line.</summary>
    public static async Task<HashSet<(int NoteSheetId, int EmployeeId)>> GetUsedPairsAsync(
        Entity db, IReadOnlyCollection<int> noteSheetIds, CancellationToken ct)
    {
        if (noteSheetIds.Count == 0) return new();

        var rows = await (
            from d in db.PostingOrderDetail.AsNoTracking()
            join pm in db.PostingOrderMaster.AsNoTracking() on d.PostingOrderMasterId equals pm.Id
            where !pm.IsDeleted && noteSheetIds.Contains(d.NoteSheetId ?? pm.NoteSheetId)
            select new { NoteSheetId = d.NoteSheetId ?? pm.NoteSheetId, d.EmployeeId }
        ).Distinct().ToListAsync(ct);

        return rows.Select(r => (r.NoteSheetId, r.EmployeeId)).ToHashSet();
    }
}
