using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using CommonCodeModel = rab.Models.CommonCode;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.Posting;

public class RemoveDraftPostingDetailsHandler : IRequestHandler<RemoveDraftPostingDetailsRequest, ResultViewModel>
{
    private readonly Entity _db;
    private readonly IHttpContextAccessor _httpContext;

    public RemoveDraftPostingDetailsHandler(Entity db, IHttpContextAccessor httpContext)
    {
        _db = db;
        _httpContext = httpContext;
    }

    public async Task<ResultViewModel> Handle(RemoveDraftPostingDetailsRequest request, CancellationToken cancellationToken)
    {
        if (request.DetailIds == null || request.DetailIds.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "No detail IDs provided." };

        // Resolve the precise notesheet stage BEFORE any deletion.
        var noteSheetStatus = await ResolveNoteSheetStatusAsync(request.NoteSheetId, cancellationToken);

        if (request.IsInterPosting)
            return await HandleInterPosting(request, noteSheetStatus, cancellationToken);
        else
            return await HandleNewPosting(request, noteSheetStatus, cancellationToken);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private string CurrentUser() =>
        _httpContext.HttpContext?.User?.Identity?.Name ?? "system";

    /// <summary>
    /// Looks up NoteSheetInfo and returns a precise human-readable stage string.
    /// Falls back to "Draft" when no notesheet context is available.
    /// </summary>
    private async Task<string> ResolveNoteSheetStatusAsync(int? noteSheetId, CancellationToken ct)
    {
        if (noteSheetId == null)
            return "Draft";

        var ns = await _db.NoteSheetInfo
            .Where(n => n.NoteSheetId == noteSheetId.Value)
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

    /// <summary>
    /// For each unique TransferRabUnitId, walks up the CommonCode parent chain via BFS
    /// to collect unit name, wing, branch, and section names.
    /// Returns a dictionary keyed by unit ID.
    /// </summary>
    private async Task<Dictionary<int, (string unitName, string wingName, string branchName, string sectionName)>>
        ResolveUnitHierarchiesAsync(IEnumerable<int?> unitIds, CancellationToken ct)
    {
        var result = new Dictionary<int, (string, string, string, string)>();

        var distinctIds = unitIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (distinctIds.Count == 0)
            return result;

        // BFS: load all codes reachable via ParentCodeId from the starting unit IDs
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

        // For each starting unit, walk its ancestor chain and categorize by CodeType
        foreach (var startId in distinctIds)
        {
            string unitName = null, wingName = null, branchName = null, sectionName = null;

            var currentId = (int?)startId;
            var visited = new HashSet<int>();
            while (currentId.HasValue && allCodes.TryGetValue(currentId.Value, out var code) && visited.Add(currentId.Value))
            {
                var type = code.CodeType?.ToLowerInvariant() ?? "";

                // The first node is the unit itself
                if (currentId == startId)
                    unitName = code.CodeValueEN;

                if (type.Contains("wing"))
                    wingName = code.CodeValueEN;
                else if (type.Contains("branch"))
                    branchName = code.CodeValueEN;
                else if (type.Contains("section"))
                    sectionName = code.CodeValueEN;

                currentId = code.ParentCodeId;
            }

            result[startId] = (unitName, wingName, branchName, sectionName);
        }

        return result;
    }

    // ── New Posting ───────────────────────────────────────────────────────

    private async Task<ResultViewModel> HandleNewPosting(
        RemoveDraftPostingDetailsRequest request,
        string noteSheetStatus,
        CancellationToken cancellationToken)
    {
        var details = await _db.DraftPostingDetail
            .Where(d => d.DraftPostingMasterId == request.DraftPostingMasterId
                        && request.DetailIds.Contains(d.Id))
            .ToListAsync(cancellationToken);

        if (details.Count == 0)
            return new ResultViewModel { StatusCode = 404, Description = "No matching detail records found." };

        var totalCount = await _db.DraftPostingDetail
            .CountAsync(d => d.DraftPostingMasterId == request.DraftPostingMasterId, cancellationToken);
        var isLastRemoval = (totalCount - details.Count) == 0;

        // Fetch posting order number
        var draftPostingNo = await _db.DraftPostingMaster
            .Where(m => m.Id == request.DraftPostingMasterId)
            .Select(m => m.DraftPostingNo)
            .FirstOrDefaultAsync(cancellationToken);

        // Resolve unit hierarchy for all unique transfer unit IDs
        var unitHierarchies = await ResolveUnitHierarchiesAsync(
            details.Select(d => d.TransferRabUnitId), cancellationToken);

        var removedBy = CurrentUser();
        var removedDate = DateTimeOffset.UtcNow;

        foreach (var detail in details)
        {
            var (unitName, wingName, branchName, sectionName) = detail.TransferRabUnitId.HasValue
                ? unitHierarchies.GetValueOrDefault(detail.TransferRabUnitId.Value)
                : default;

            _db.PostingMemberRemovalHistory.Add(new PostingMemberRemovalHistory
            {
                DraftPostingMasterId         = request.DraftPostingMasterId,
                IsInterPosting               = false,
                DraftPostingNo               = draftPostingNo,
                EmployeeId                   = detail.EmployeeId,
                OriginalTransferRabUnitId    = detail.TransferRabUnitId,
                OriginalTransferRabUnitName  = unitName,
                OriginalTransferWingName     = wingName,
                OriginalTransferBranchName   = branchName,
                OriginalTransferSectionName  = sectionName,
                OriginalRemarks              = detail.Remarks,
                NoteSheetId                  = request.NoteSheetId,
                NoteSheetNo                  = request.NoteSheetNo,
                NoteSheetStatusAtRemoval     = noteSheetStatus,
                CreatedBy                    = removedBy,
                CreatedDate                  = removedDate
            });
        }

        _db.DraftPostingDetail.RemoveRange(details);

        var employeeIds = details.Select(d => d.EmployeeId).Distinct().ToList();
        var employees = await _db.EmployeeInfo
            .Where(e => employeeIds.Contains(e.EmployeeID))
            .ToListAsync(cancellationToken);
        foreach (var emp in employees)
        {
            emp.PostingStatus            = rab.Models.PostingStatus.Supernumerary;
            emp.IsSendingNotesheetStatus = null;
            emp.SendingRemark = null;
            emp.SendingRemarkType = null;
        }

        await _db.SaveChangesAsync(cancellationToken);

        // If the last employee was removed and a notesheet exists, auto-cancel the notesheet (new posting)
        if (isLastRemoval && request.NoteSheetId.HasValue)
            await CancelNoteSheetAsync(request.NoteSheetId.Value, removedBy, removedDate, cancellationToken);

        var msg = isLastRemoval && request.NoteSheetId.HasValue
            ? $"{details.Count} employee(s) removed. Notesheet auto-cancelled (no remaining members)."
            : $"{details.Count} employee(s) removed from posting list.";
        return new ResultViewModel { StatusCode = 200, Description = msg };
    }

    // ── Inter Posting ─────────────────────────────────────────────────────

    private async Task<ResultViewModel> HandleInterPosting(
        RemoveDraftPostingDetailsRequest request,
        string noteSheetStatus,
        CancellationToken cancellationToken)
    {
        var details = await _db.DraftInterPostingDetail
            .Where(d => d.DraftInterPostingMasterId == request.DraftPostingMasterId
                        && request.DetailIds.Contains(d.Id))
            .ToListAsync(cancellationToken);

        if (details.Count == 0)
            return new ResultViewModel { StatusCode = 404, Description = "No matching detail records found." };

        var totalCount = await _db.DraftInterPostingDetail
            .CountAsync(d => d.DraftInterPostingMasterId == request.DraftPostingMasterId, cancellationToken);
        var isLastRemoval = (totalCount - details.Count) == 0;

        // Fetch inter posting order number
        var draftPostingNo = await _db.DraftInterPostingMaster
            .Where(m => m.Id == request.DraftPostingMasterId)
            .Select(m => m.DraftInterPostingNo)
            .FirstOrDefaultAsync(cancellationToken);

        // Resolve unit hierarchy for all unique transfer unit IDs
        var unitHierarchies = await ResolveUnitHierarchiesAsync(
            details.Select(d => d.TransferRabUnitId), cancellationToken);

        var removedBy = CurrentUser();
        var removedDate = DateTimeOffset.UtcNow;

        foreach (var detail in details)
        {
            var (unitName, wingName, branchName, sectionName) = detail.TransferRabUnitId.HasValue
                ? unitHierarchies.GetValueOrDefault(detail.TransferRabUnitId.Value)
                : default;

            _db.PostingMemberRemovalHistory.Add(new PostingMemberRemovalHistory
            {
                DraftPostingMasterId         = request.DraftPostingMasterId,
                IsInterPosting               = true,
                DraftPostingNo               = draftPostingNo,
                EmployeeId                   = detail.EmployeeId,
                OriginalTransferRabUnitId    = detail.TransferRabUnitId,
                OriginalTransferRabUnitName  = unitName,
                OriginalTransferWingName     = wingName,
                OriginalTransferBranchName   = branchName,
                OriginalTransferSectionName  = sectionName,
                OriginalRemarks              = detail.Remarks,
                NoteSheetId                  = request.NoteSheetId,
                NoteSheetNo                  = request.NoteSheetNo,
                NoteSheetStatusAtRemoval     = noteSheetStatus,
                CreatedBy                    = removedBy,
                CreatedDate                  = removedDate
            });
        }

        _db.DraftInterPostingDetail.RemoveRange(details);

        var employeeIds = details.Select(d => d.EmployeeId).Distinct().ToList();
        var employees = await _db.EmployeeInfo
            .Where(e => employeeIds.Contains(e.EmployeeID))
            .ToListAsync(cancellationToken);
        foreach (var emp in employees)
        {
            emp.PostingStatus            = rab.Models.PostingStatus.Servings;
            emp.IsSendingNotesheetStatus = null;
            emp.InterPostingRemark = null;
            emp.InterPostingRemarkType = null;
        }

        await _db.SaveChangesAsync(cancellationToken);

        // If the last employee was removed and a notesheet exists, auto-cancel the notesheet
        if (isLastRemoval && request.NoteSheetId.HasValue)
            await CancelNoteSheetAsync(request.NoteSheetId.Value, removedBy, removedDate, cancellationToken);

        var msg = isLastRemoval && request.NoteSheetId.HasValue
            ? $"{details.Count} employee(s) removed. Notesheet auto-cancelled (no remaining members)."
            : $"{details.Count} employee(s) removed from posting list.";
        return new ResultViewModel { StatusCode = 200, Description = msg };
    }

    // ── Notesheet Auto-Cancel ─────────────────────────────────────────────

    private async Task CancelNoteSheetAsync(int noteSheetId, string cancelledBy, DateTimeOffset cancelledAt, CancellationToken ct)
    {
        var noteSheet = await _db.NoteSheetInfo
            .FirstOrDefaultAsync(n => n.NoteSheetId == noteSheetId, ct);

        if (noteSheet == null || noteSheet.CurrentStatus == NoteSheetCurrentStatus.Cancel)
            return;

        noteSheet.CurrentStatus  = NoteSheetCurrentStatus.Cancel;
        noteSheet.LastUpdatedBy  = cancelledBy;
        noteSheet.Lastupdate     = cancelledAt;

        await _db.SaveChangesAsync(ct);
    }
}
