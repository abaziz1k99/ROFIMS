using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;

namespace Data;

public static class InterPostingWorkplaceSnapshots
{
    public static async Task ApplyToDraftAsync(Entity db, int draftMasterId,
        List<VwDraftInterPostingWithEmployees> rows, CancellationToken ct)
    {
        var json = await db.NoteSheetInfo.AsNoTracking()
            .Where(n => !n.IsDeleted && n.NoteSheetType == NoteSheetType.InterPosting
                && n.DraftPostingMasterId == draftMasterId && n.InterPostingWorkplaceSnapshotJson != null)
            .OrderBy(n => n.NoteSheetId)
            .Select(n => n.InterPostingWorkplaceSnapshotJson)
            .FirstOrDefaultAsync(ct);
        InterPostingWorkplaceSnapshot.Apply(json, rows);
    }

    public static async Task ApplyToOrdersAsync(Entity db,
        List<VwNewPostingOrderWithEmployees> rows, CancellationToken ct)
    {
        // Older deployed views expose the master's primary notesheet for every line.
        // Use the detail's source so split/merged orders retain each member's snapshot.
        var detailIds = rows.Where(row => row.PostingType == PostingType.InterPosting)
            .Select(row => row.PostingOrderDetailId).ToList();
        if (detailIds.Count == 0) return;
        var sources = await db.PostingOrderDetail.AsNoTracking()
            .Where(d => detailIds.Contains(d.Id))
            .Select(d => new { d.Id, d.NoteSheetId })
            .ToDictionaryAsync(d => d.Id, d => d.NoteSheetId, ct);
        foreach (var row in rows)
            if (sources.TryGetValue(row.PostingOrderDetailId, out var source) && source.HasValue)
                row.NoteSheetId = source.Value;
        var ids = rows.Where(row => row.PostingType == PostingType.InterPosting)
            .Select(row => row.NoteSheetId).Distinct().ToList();
        if (ids.Count == 0) return;
        var snapshots = await db.NoteSheetInfo.AsNoTracking()
            .Where(n => ids.Contains(n.NoteSheetId) && n.NoteSheetType == NoteSheetType.InterPosting)
            .Select(n => new { n.NoteSheetId, n.InterPostingWorkplaceSnapshotJson })
            .ToDictionaryAsync(n => n.NoteSheetId, n => n.InterPostingWorkplaceSnapshotJson, ct);
        InterPostingWorkplaceSnapshot.Apply(snapshots, rows);
    }
}
