using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Queries.Posting;
using rab.Model.Enums;
using rab.Models;

namespace Handler.Posting;

public class GetRemainingNoteSheetMembersHandler
    : IRequestHandler<GetRemainingNoteSheetMembersRequest, List<JsonObject>>
{
    // Same casing the API uses for every other response (camelCase).
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);

    private readonly Entity _db;

    public GetRemainingNoteSheetMembersHandler(Entity db) => _db = db;

    public async Task<List<JsonObject>> Handle(GetRemainingNoteSheetMembersRequest request, CancellationToken cancellationToken)
    {
        var ids = (request.NoteSheetIds ?? new List<int>()).Where(i => i > 0).Distinct().ToList();
        if (ids.Count == 0) return new();

        var isInter = request.PostingType == NoteSheetType.InterPosting;
        var noteSheetType = isInter ? NoteSheetType.InterPosting : NoteSheetType.NewPosting;

        var noteSheets = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(ns => ids.Contains(ns.NoteSheetId)
                && ns.NoteSheetType == noteSheetType
                && ns.FinalApprovalStatus == ApprovalStatus.Approve
                && ns.DraftPostingMasterId != null)
            .Select(ns => new { ns.NoteSheetId, ns.NoteSheetNo, DraftPostingMasterId = ns.DraftPostingMasterId!.Value, ns.InterPostingWorkplaceSnapshotJson })
            .ToListAsync(cancellationToken);
        // Keep the caller's notesheet order (first selected = primary).
        noteSheets = noteSheets.OrderBy(ns => ids.IndexOf(ns.NoteSheetId)).ToList();

        var used = await PostingOrderMemberUsage.GetUsedPairsAsync(
            _db, noteSheets.Select(n => n.NoteSheetId).ToList(), cancellationToken);

        var result = new List<JsonObject>();
        foreach (var ns in noteSheets)
        {
            // The draft SPs return members already in posting order — reuse them so the rows
            // (and their order) match what the generate page showed before split/merge.
            IEnumerable<(int EmployeeId, object Row)> rows;
            if (isInter)
            {
                if (_db.OrganizationScopeRestricted && !await _db.DraftInterPostingMaster.AnyAsync(m => m.Id == ns.DraftPostingMasterId, cancellationToken)) continue;
                var param = new SqlParameter("@DraftInterPostingMasterId", ns.DraftPostingMasterId);
                var list = await _db.VwDraftInterPostingWithEmployees
                    .FromSqlRaw("EXEC [dbo].[sp_GetDraftInterPostingEmployees] @DraftInterPostingMasterId", param)
                    // Parent scope is checked before executing this noncomposable procedure.
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);
                InterPostingWorkplaceSnapshot.Apply(ns.InterPostingWorkplaceSnapshotJson, list);
                rows = list.Select(r => (r.EmployeeId, (object)r));
            }
            else
            {
                if (_db.OrganizationScopeRestricted && !await _db.DraftPostingMaster.AnyAsync(m => m.Id == ns.DraftPostingMasterId, cancellationToken)) continue;
                var param = new SqlParameter("@DraftPostingMasterId", ns.DraftPostingMasterId);
                var list = await _db.VwDraftPostingWithEmployees
                    .FromSqlRaw("EXEC [dbo].[sp_GetDraftPostingEmployees] @DraftPostingMasterId", param)
                    // Parent scope is checked before executing this noncomposable procedure.
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);
                rows = list.Select(r => (r.EmployeeId, (object)r));
            }

            foreach (var (employeeId, row) in rows)
            {
                if (used.Contains((ns.NoteSheetId, employeeId))) continue;
                var json = JsonSerializer.SerializeToNode(row, row.GetType(), WebJson)!.AsObject();
                json["noteSheetId"] = ns.NoteSheetId;
                json["noteSheetNo"] = ns.NoteSheetNo;
                result.Add(json);
            }
        }

        return result;
    }
}
