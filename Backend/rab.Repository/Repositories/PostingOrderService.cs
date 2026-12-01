using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using rab.Model.Enums;
using ViewModels;
using Data;

namespace Repositories;

public class PostingOrderService : IPostingOrderService
{
    private readonly Entity _db;

    public PostingOrderService(Entity db)
    {
        _db = db;
    }

    public async Task<ResultViewModel> CreatePostingOrderAsync(
        string postingOrderNo,
        string postingOrderDate,
        string postingType,
        int noteSheetId,
        int? refPostingOrderMasterId,
        string referenceNumber,
        string subject,
        string mainText,
        string subText,
        string textType,
        string filesReferences,
        string remarks,
        string footerText,
        List<int> employeeIds,
        string createdBy,
        CancellationToken cancellationToken = default,
        int? postingOrderNumberConfigId = null,
        int? approvalEmployeeId = null,
        List<PostingOrderMemberInput> members = null)
    {
        // Split / merge: the order's members are (notesheet, employee) pairs. The legacy
        // single-notesheet input (NoteSheetId + EmployeeIds) maps onto the same shape.
        if ((members == null || members.Count == 0) && noteSheetId > 0 && employeeIds != null)
            members = employeeIds.Select(id => new PostingOrderMemberInput { NoteSheetId = noteSheetId, EmployeeId = id }).ToList();

        members = (members ?? new List<PostingOrderMemberInput>())
            .Where(m => m != null && m.NoteSheetId > 0 && m.EmployeeId > 0)
            .GroupBy(m => new { m.NoteSheetId, m.EmployeeId })
            .Select(g => g.First())
            .ToList();

        if (members.Count == 0)
            return new ResultViewModel { StatusCode = 400, Description = "Select at least one employee." };
        if (!DateOnly.TryParse(postingOrderDate, out var orderDate))
            return new ResultViewModel { StatusCode = 400, Description = "Invalid posting order date." };

        // One line per employee per order — the per-member handlers (remove, cancel joining,
        // receive) look a member up by (order, employee).
        var twice = members.GroupBy(m => m.EmployeeId).FirstOrDefault(g => g.Count() > 1);
        if (twice != null)
            return new ResultViewModel { StatusCode = 400, Description = $"Employee {twice.Key} is selected from more than one notesheet — an order can hold a member only once." };

        var pType = postingType ?? PostingType.NewPosting;
        var isInter = pType == PostingType.InterPosting;
        var expectedNoteSheetType = isInter ? NoteSheetType.InterPosting : NoteSheetType.NewPosting;

        // Primary notesheet = the first selected one (the legacy NoteSheetId when given).
        var noteSheetIds = members.Select(m => m.NoteSheetId).Distinct().ToList();
        var primaryNoteSheetId = noteSheetId > 0 && noteSheetIds.Contains(noteSheetId) ? noteSheetId : noteSheetIds[0];

        var noteSheets = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(n => noteSheetIds.Contains(n.NoteSheetId) && !n.IsDeleted)
            .ToListAsync(cancellationToken);
        var nsMap = noteSheets.ToDictionary(n => n.NoteSheetId);

        foreach (var id in noteSheetIds)
        {
            if (!nsMap.TryGetValue(id, out var ns))
                return new ResultViewModel { StatusCode = 404, Description = $"NoteSheet {id} not found." };
            if (ns.NoteSheetType != expectedNoteSheetType)
                return new ResultViewModel { StatusCode = 400, Description = $"NoteSheet {ns.NoteSheetNo} is not a {expectedNoteSheetType} notesheet." };
            if (ns.FinalApprovalStatus != rab.Model.Enums.ApprovalStatus.Approve)
                return new ResultViewModel { StatusCode = 400, Description = $"NoteSheet {ns.NoteSheetNo} is not approved." };
            if (ns.IsPostingOrderClosed)
                return new ResultViewModel { StatusCode = 400, Description = $"NoteSheet {ns.NoteSheetNo} is closed for posting orders." };
            if (!ns.DraftPostingMasterId.HasValue)
                return new ResultViewModel { StatusCode = 400, Description = $"NoteSheet {ns.NoteSheetNo} has no draft posting linked." };
        }

        // One order has one language: Bangla and English notesheets cannot be merged.
        if (noteSheets.Select(n => n.TextType == 1).Distinct().Count() > 1)
            return new ResultViewModel { StatusCode = 400, Description = "Bangla and English notesheets cannot be merged into one order." };

        // Each member must be in its notesheet's draft. Keep the draft row (detail id +
        // transfer unit) for the PostingReceive rows below.
        var draftByNoteSheet = noteSheets.ToDictionary(n => n.NoteSheetId, n => n.DraftPostingMasterId!.Value);
        var draftMasterIds = draftByNoteSheet.Values.Distinct().ToList();
        var memberEmpIds = members.Select(m => m.EmployeeId).Distinct().ToList();
        var draftRows = isInter
            ? await _db.DraftInterPostingDetail.AsNoTracking()
                .Where(d => draftMasterIds.Contains(d.DraftInterPostingMasterId) && memberEmpIds.Contains(d.EmployeeId))
                .Select(d => new DraftMemberRow(d.DraftInterPostingMasterId, d.Id, d.EmployeeId, d.TransferRabUnitId, d.InterPostingRemark, d.InterPostingRemarkType, d.InterPostingRemarkCapturedAt))
                .ToListAsync(cancellationToken)
            : await _db.DraftPostingDetail.AsNoTracking()
                .Where(d => draftMasterIds.Contains(d.DraftPostingMasterId) && memberEmpIds.Contains(d.EmployeeId))
                .Select(d => new DraftMemberRow(d.DraftPostingMasterId, d.Id, d.EmployeeId, d.TransferRabUnitId, d.SendingRemark, d.SendingRemarkType, d.SendingRemarkCapturedAt))
                .ToListAsync(cancellationToken);
        var draftRowMap = draftRows
            .GroupBy(r => (r.DraftMasterId, r.EmployeeId))
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var m in members)
        {
            if (!draftRowMap.ContainsKey((draftByNoteSheet[m.NoteSheetId], m.EmployeeId)))
                return new ResultViewModel { StatusCode = 400, Description = $"Employee {m.EmployeeId} is not a member of notesheet {nsMap[m.NoteSheetId].NoteSheetNo}." };
        }

        var isBangla = string.Equals(textType, "bn", StringComparison.OrdinalIgnoreCase);
        var user = createdBy ?? "system";

        // The DbContext uses EnableRetryOnFailure, so a user-initiated transaction must run
        // through the execution strategy to be retried as one unit.
        var strategy = _db.Database.CreateExecutionStrategy();
        try
        {
            return await strategy.ExecuteAsync(async () =>
            {
                _db.ChangeTracker.Clear();
                await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

                // Serialise generators on the same notesheets: the UPDLOCK on the NoteSheetInfo rows
                // is held to commit, so a second user picking the same members waits here and then
                // sees the first user's lines. The unique index is the backstop.
                var idList = string.Join(",", noteSheetIds.OrderBy(i => i));
                await _db.Database.ExecuteSqlRawAsync(
                    $"SELECT NoteSheetId FROM dbo.NoteSheetInfo WITH (UPDLOCK, ROWLOCK) WHERE NoteSheetId IN ({idList})",
                    cancellationToken);

                // A member already on an order line for that notesheet (including removed lines —
                // removed members do not go back to "remaining") cannot be used again.
                var usedPairs = await (
                    from d in _db.PostingOrderDetail
                    join pm in _db.PostingOrderMaster on d.PostingOrderMasterId equals pm.Id
                    where !pm.IsDeleted
                        && memberEmpIds.Contains(d.EmployeeId)
                        && noteSheetIds.Contains(d.NoteSheetId ?? pm.NoteSheetId)
                    select new { NoteSheetId = d.NoteSheetId ?? pm.NoteSheetId, d.EmployeeId }
                ).ToListAsync(cancellationToken);
                var usedSet = usedPairs.Select(p => (p.NoteSheetId, p.EmployeeId)).ToHashSet();
                var used = members.Count(m => usedSet.Contains((m.NoteSheetId, m.EmployeeId)));
                if (used > 0)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return new ResultViewModel
                    {
                        StatusCode = 409,
                        Description = $"{used} selected member(s) are already in another posting order. Reload the members and try again."
                    };
                }

                // Auto-generate PostingOrderNo from PostingOrderNumberConfig if not provided
                var generatedNo = postingOrderNo?.Trim();
                if (string.IsNullOrWhiteSpace(generatedNo))
                {
                    var config = postingOrderNumberConfigId.HasValue && postingOrderNumberConfigId.Value > 0
                        ? await _db.PostingOrderNumberConfig
                            .FirstOrDefaultAsync(c => c.ConfigId == postingOrderNumberConfigId.Value && c.Status, cancellationToken)
                        : await _db.PostingOrderNumberConfig
                            .FirstOrDefaultAsync(c => c.PostingType == pType && c.Status, cancellationToken);
                    if (config == null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return new ResultViewModel { StatusCode = 400, Description = $"PostingOrderNumberConfig not found for type '{pType}'." };
                    }

                    var now2 = DateTimeOffset.UtcNow;
                    // The reset applies ONLY to dated sequences (IncludeDate), and only when the YEAR
                    // rolls over — the number carries the year, so restarting keeps it unique. A number
                    // with no date in it is one continuous run and must never restart, and a month
                    // rollover never resets either (the month is not part of the uniqueness).
                    if (config.IncludeDate && config.CurrentYear != now2.Year)
                        config.CurrentNumber = config.StartNumber - 1;
                    config.CurrentYear = now2.Year;
                    config.CurrentMonth = now2.Month;
                    config.CurrentNumber++;

                    // Language comes from the order's TextType (a merged order has no single notesheet).
                    var prefix = isBangla && !string.IsNullOrEmpty(config.PrefixBN) ? config.PrefixBN : config.Prefix;
                    var yearStr = now2.Year.ToString();
                    var monthStr = now2.Month.ToString("D2");
                    var numberStr = config.CurrentNumber.ToString();

                    if (isBangla)
                    {
                        yearStr = ToBanglaDigits(yearStr);
                        monthStr = ToBanglaDigits(monthStr);
                        numberStr = ToBanglaDigits(numberStr);
                    }

                    generatedNo = config.IncludeDate ? $"{prefix} {yearStr}/{monthStr}/{numberStr}" : $"{prefix} {numberStr}";
                    config.Lastupdate = now2;
                }

                var now = DateTimeOffset.UtcNow;

                var master = new PostingOrderMaster
                {
                    PostingOrderNo = generatedNo,
                    PostingOrderDate = orderDate,
                    PostingType = pType,
                    NoteSheetId = primaryNoteSheetId,
                    RefPostingOrderMasterId = refPostingOrderMasterId,
                    ReferenceNumber = referenceNumber,
                    Subject = subject,
                    MainText = mainText,
                    SubText = subText,
                    TextType = textType,
                    FilesReferences = filesReferences,
                    Remarks = remarks,
                    FooterText = footerText,
                    Status = "Draft",
                    ApprovalEmployeeId = approvalEmployeeId,
                    ApprovalStatus = approvalEmployeeId.HasValue ? rab.Model.Enums.ApprovalStatus.Pending : null,
                    CreatedBy = user,
                    CreatedDate = now
                };
                _db.PostingOrderMaster.Add(master);

                foreach (var m in members)
                {
                    _db.PostingOrderDetail.Add(new PostingOrderDetail
                    {
                        PostingOrderMaster = master,
                        NoteSheetId = m.NoteSheetId,
                        EmployeeId = m.EmployeeId,
                        JoinStatus = PostingJoinStatus.Pending,
                        AddedBy = user,
                        InsertDate = now
                    });
                }

                // Ensure PostingReceive records exist for each member, per source notesheet (each
                // notesheet has its own draft). They may already exist from notesheet approval.
                var existingPr = await _db.PostingReceive
                    .Where(pr => draftMasterIds.Contains(pr.DraftPostingMasterId)
                              && pr.NoteSheetId.HasValue && noteSheetIds.Contains(pr.NoteSheetId.Value)
                              && memberEmpIds.Contains(pr.EmployeeId))
                    .Select(pr => new { NoteSheetId = pr.NoteSheetId!.Value, pr.DraftPostingMasterId, pr.EmployeeId })
                    .ToListAsync(cancellationToken);
                var existingPrSet = existingPr
                    .Where(pr => draftByNoteSheet[pr.NoteSheetId] == pr.DraftPostingMasterId)
                    .Select(pr => (pr.NoteSheetId, pr.EmployeeId))
                    .ToHashSet();

                foreach (var m in members)
                {
                    if (existingPrSet.Contains((m.NoteSheetId, m.EmployeeId))) continue;
                    var draftMasterId = draftByNoteSheet[m.NoteSheetId];
                    var d = draftRowMap[(draftMasterId, m.EmployeeId)];
                    _db.PostingReceive.Add(new PostingReceive
                    {
                        DraftPostingMasterId = draftMasterId,
                        DraftPostingDetailId = d.Id,
                        NoteSheetId = m.NoteSheetId,
                        EmployeeId = m.EmployeeId,
                        TransferRabUnitId = d.TransferRabUnitId,
                        SendingRemark = d.SendingRemark,
                        SendingRemarkType = d.SendingRemarkType,
                        SendingRemarkCapturedAt = d.SendingRemarkCapturedAt,
                        ReceiveStatus = PostingReceiveStatus.Pending,
                        CreatedBy = user,
                        CreatedDate = now
                    });
                }

                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new ResultViewModel { StatusCode = 200, Description = "Posting Order created successfully.", Data = master.Id };
            });
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            _db.ChangeTracker.Clear();
            return new ResultViewModel
            {
                StatusCode = 409,
                Description = "Some selected member(s) were just put in another posting order. Reload the members and try again."
            };
        }
    }

    private sealed record DraftMemberRow(int DraftMasterId, int Id, int EmployeeId, int? TransferRabUnitId, string SendingRemark, string SendingRemarkType, DateTimeOffset? SendingRemarkCapturedAt);

    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is Microsoft.Data.SqlClient.SqlException sql && (sql.Number == 2601 || sql.Number == 2627);

    public async Task<ResultViewModel> UpdatePostingOrderAsync(
        int id,
        string postingOrderNo,
        string postingOrderDate,
        string postingType,
        int? refPostingOrderMasterId,
        string referenceNumber,
        string subject,
        string mainText,
        string subText,
        string textType,
        string filesReferences,
        string status,
        string remarks,
        string footerText,
        List<int> employeeIds,
        string updatedBy,
        CancellationToken cancellationToken = default,
        int? approvalEmployeeId = null)
    {
        var master = await _db.PostingOrderMaster
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Posting Order not found." };
        if (!DateOnly.TryParse(postingOrderDate, out var orderDate))
            return new ResultViewModel { StatusCode = 400, Description = "Invalid posting order date." };

        var user = updatedBy ?? "system";
        var now = DateTimeOffset.UtcNow;

        master.PostingOrderNo = postingOrderNo?.Trim() ?? master.PostingOrderNo;
        master.PostingOrderDate = orderDate;
        master.PostingType = postingType ?? master.PostingType;
        master.RefPostingOrderMasterId = refPostingOrderMasterId;
        master.ReferenceNumber = referenceNumber;
        master.Subject = subject;
        master.MainText = mainText;
        master.SubText = subText;
        master.TextType = textType;
        master.FilesReferences = filesReferences;
        master.Status = status ?? master.Status;
        master.Remarks = remarks;
        master.FooterText = footerText;
        master.ApprovalEmployeeId = approvalEmployeeId;
        master.LastUpdatedBy = user;
        master.Lastupdate = now;

        if (employeeIds != null && employeeIds.Count > 0)
        {
            var existingDetails = await _db.PostingOrderDetail
                .Where(d => d.PostingOrderMasterId == master.Id)
                .ToListAsync(cancellationToken);

            // Split / merge: each line keeps its own source notesheet. Rows are hard-deleted and
            // re-added below, so remember every member's notesheet (prefer the active line).
            var sourceNoteSheetByEmp = existingDetails
                .OrderBy(d => d.IsDeleted)
                .GroupBy(d => d.EmployeeId)
                .ToDictionary(g => g.Key, g => g.First().NoteSheetId ?? master.NoteSheetId);

            var newDistinctIds = employeeIds.Distinct().ToHashSet();
            var removedEmpIds = existingDetails
                .Select(d => d.EmployeeId)
                .Where(id => !newDistinctIds.Contains(id))
                .Distinct()
                .ToList();

            var isInterPosting = (postingType ?? master.PostingType) == PostingType.InterPosting;

            // Removal history, per source notesheet (each has its own draft).
            foreach (var group in removedEmpIds.GroupBy(id => sourceNoteSheetByEmp[id]))
            {
                var groupNoteSheetId = group.Key;
                var groupEmpIds = group.ToList();

                var nsInfo = await _db.NoteSheetInfo
                    .AsNoTracking()
                    .Where(n => n.NoteSheetId == groupNoteSheetId)
                    .Select(n => new { n.NoteSheetNo, n.DraftPostingMasterId, n.CurrentStatus, n.FinalApprovalStatus })
                    .FirstOrDefaultAsync(cancellationToken);

                var draftMasterId = nsInfo?.DraftPostingMasterId ?? 0;
                if (draftMasterId <= 0) continue;

                var nsStatus = ResolveNoteSheetStatus(nsInfo?.CurrentStatus, nsInfo?.FinalApprovalStatus);

                string draftPostingNo = isInterPosting
                    ? await _db.DraftInterPostingMaster
                        .Where(m => m.Id == draftMasterId)
                        .Select(m => m.DraftInterPostingNo)
                        .FirstOrDefaultAsync(cancellationToken)
                    : await _db.DraftPostingMaster
                        .Where(m => m.Id == draftMasterId)
                        .Select(m => m.DraftPostingNo)
                        .FirstOrDefaultAsync(cancellationToken);

                var empTransferMap = new Dictionary<int, (int? unitId, string remarks)>();
                List<int?> unitIds;

                if (isInterPosting)
                {
                    var details = await _db.DraftInterPostingDetail
                        .Where(d => d.DraftInterPostingMasterId == draftMasterId && groupEmpIds.Contains(d.EmployeeId))
                        .ToListAsync(cancellationToken);
                    foreach (var d in details)
                        empTransferMap[d.EmployeeId] = (d.TransferRabUnitId, d.Remarks);
                    unitIds = details.Select(d => d.TransferRabUnitId).ToList<int?>();
                }
                else
                {
                    var details = await _db.DraftPostingDetail
                        .Where(d => d.DraftPostingMasterId == draftMasterId && groupEmpIds.Contains(d.EmployeeId))
                        .ToListAsync(cancellationToken);
                    foreach (var d in details)
                        empTransferMap[d.EmployeeId] = (d.TransferRabUnitId, d.Remarks);
                    unitIds = details.Select(d => d.TransferRabUnitId).ToList<int?>();
                }

                var unitHierarchies = await ResolveUnitHierarchiesAsync(unitIds, cancellationToken);
                var removedDate = DateTimeOffset.UtcNow;

                foreach (var empId in groupEmpIds)
                {
                    empTransferMap.TryGetValue(empId, out var transferInfo);
                    var (unitName, wingName, branchName, sectionName) = transferInfo.unitId.HasValue
                        ? unitHierarchies.GetValueOrDefault(transferInfo.unitId.Value)
                        : default;

                    _db.PostingMemberRemovalHistory.Add(new PostingMemberRemovalHistory
                    {
                        DraftPostingMasterId        = draftMasterId,
                        IsInterPosting              = isInterPosting,
                        DraftPostingNo              = draftPostingNo,
                        EmployeeId                  = empId,
                        OriginalTransferRabUnitId   = transferInfo.unitId,
                        OriginalTransferRabUnitName = unitName,
                        OriginalTransferWingName    = wingName,
                        OriginalTransferBranchName  = branchName,
                        OriginalTransferSectionName = sectionName,
                        OriginalRemarks             = transferInfo.remarks,
                        NoteSheetId                 = groupNoteSheetId,
                        NoteSheetNo                 = nsInfo?.NoteSheetNo,
                        NoteSheetStatusAtRemoval    = nsStatus,
                        CreatedBy                   = user,
                        CreatedDate                 = removedDate
                    });
                }
            }

            _db.PostingOrderDetail.RemoveRange(existingDetails);

            foreach (var empId in newDistinctIds)
            {
                _db.PostingOrderDetail.Add(new PostingOrderDetail
                {
                    PostingOrderMaster = master,
                    // Carry the line's source notesheet over; a member new to the order
                    // comes from the order's primary notesheet.
                    NoteSheetId = sourceNoteSheetByEmp.TryGetValue(empId, out var srcNs) ? srcNs : master.NoteSheetId,
                    EmployeeId = empId,
                    JoinStatus = PostingJoinStatus.Pending,
                    AddedBy = user,
                    InsertDate = now
                });
            }
        }

        await _db.SaveChangesAsync(cancellationToken);

        return new ResultViewModel { StatusCode = 200, Description = "Posting Order updated successfully." };
    }

    public async Task<List<PostingOrderMasterDto>> GetPostingOrderMastersAsync(CancellationToken cancellationToken = default)
    {
        var masters = await _db.PostingOrderMaster
            .AsNoTracking()
            .Where(m => !m.IsDeleted)
            .OrderByDescending(m => m.CreatedDate)
            .ToListAsync(cancellationToken);

        var ids = masters.Select(m => m.Id).ToList();
        var counts = await _db.PostingOrderDetail
            .AsNoTracking()
            .Where(d => ids.Contains(d.PostingOrderMasterId) && !d.IsDeleted)
            .GroupBy(d => d.PostingOrderMasterId)
            .Select(g => new { MasterId = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var countMap = counts.ToDictionary(x => x.MasterId, x => x.Count);

        // Split / merge: an order's source notesheets = its primary notesheet + every line's notesheet.
        var sourceNoteSheetMap = await LoadSourceNoteSheetIdsAsync(masters, cancellationToken);

        var noteSheetIds = sourceNoteSheetMap.Values.SelectMany(v => v).Distinct().ToList();
        var noteSheets = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(n => noteSheetIds.Contains(n.NoteSheetId))
            .Select(n => new { n.NoteSheetId, n.NoteSheetNo, n.EmployeeTypeIds })
            .ToListAsync(cancellationToken);
        var nsMap = noteSheets.ToDictionary(n => n.NoteSheetId, n => n.NoteSheetNo);
        var nsTypeMap = noteSheets.ToDictionary(n => n.NoteSheetId, n => n.EmployeeTypeIds);

        // Resolve approval employee names
        var approvalEmpIds = masters.Where(m => m.ApprovalEmployeeId.HasValue).Select(m => m.ApprovalEmployeeId!.Value).Distinct().ToList();
        var approvalEmpNames = new Dictionary<int, string>();
        if (approvalEmpIds.Count > 0)
        {
            var empNames = await _db.VwEmployeeList
                .AsNoTracking()
                .Where(e => approvalEmpIds.Contains(e.EmployeeID))
                .Select(e => new { e.EmployeeID, e.FullNameEN })
                .ToListAsync(cancellationToken);
            approvalEmpNames = empNames.ToDictionary(e => e.EmployeeID, e => e.FullNameEN ?? "");
        }

        return masters.Select(m =>
        {
            var srcIds = sourceNoteSheetMap[m.Id];
            var nsNos = srcIds.Select(id => nsMap.TryGetValue(id, out var no) ? no : null).Where(no => !string.IsNullOrEmpty(no)).ToList();
            // Union of member types across the source notesheets (member-type access filter).
            var typeIds = srcIds
                .Select(id => nsTypeMap.TryGetValue(id, out var t) ? t : null)
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .SelectMany(t => t.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Distinct()
                .ToList();
            return new PostingOrderMasterDto
            {
                Id = m.Id,
                PostingOrderNo = m.PostingOrderNo,
                PostingOrderDate = m.PostingOrderDate.ToString("yyyy-MM-dd"),
                PostingType = m.PostingType,
                NoteSheetId = m.NoteSheetId,
                NoteSheetIds = srcIds,
                NoteSheetNo = nsNos.Count > 0 ? string.Join(", ", nsNos) : null,
                EmployeeTypeIds = typeIds.Count > 0 ? string.Join(",", typeIds) : null,
                RefPostingOrderMasterId = m.RefPostingOrderMasterId,
                ReferenceNumber = m.ReferenceNumber,
                Subject = m.Subject,
                TextType = m.TextType,
                Status = m.Status,
                Remarks = m.Remarks,
                CreatedBy = m.CreatedBy,
                CreatedDate = m.CreatedDate,
                DetailCount = countMap.TryGetValue(m.Id, out var c) ? c : 0,
                ApprovalEmployeeId = m.ApprovalEmployeeId,
                ApprovalEmployeeName = m.ApprovalEmployeeId.HasValue && approvalEmpNames.TryGetValue(m.ApprovalEmployeeId.Value, out var aName) ? aName : null,
                ApprovalStatus = m.ApprovalStatus,
                ApprovalNote = m.ApprovalNote,
                CancelReason = m.CancelReason,
                ApprovalDate = m.ApprovalDate
            };
        }).ToList();
    }

    /// <summary>
    /// Source notesheet ids per order: the primary (master) notesheet first, then the other
    /// notesheets its lines came from (merged order), in id order.
    /// </summary>
    private async Task<Dictionary<int, List<int>>> LoadSourceNoteSheetIdsAsync(
        List<PostingOrderMaster> masters, CancellationToken cancellationToken)
    {
        var ids = masters.Select(m => m.Id).ToList();
        var lineNoteSheets = await _db.PostingOrderDetail
            .AsNoTracking()
            .Where(d => ids.Contains(d.PostingOrderMasterId) && d.NoteSheetId != null)
            .Select(d => new { d.PostingOrderMasterId, NoteSheetId = d.NoteSheetId!.Value })
            .Distinct()
            .ToListAsync(cancellationToken);
        var lineMap = lineNoteSheets
            .GroupBy(x => x.PostingOrderMasterId)
            .ToDictionary(g => g.Key, g => g.Select(x => x.NoteSheetId).OrderBy(x => x).ToList());

        return masters.ToDictionary(
            m => m.Id,
            m => new[] { m.NoteSheetId }
                .Concat(lineMap.TryGetValue(m.Id, out var l) ? l : new List<int>())
                .Distinct()
                .ToList());
    }

    public async Task<PostingOrderMasterWithDetailsDto> GetPostingOrderByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var master = await _db.PostingOrderMaster
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null) return null;

        var srcIds = (await LoadSourceNoteSheetIdsAsync(new List<PostingOrderMaster> { master }, cancellationToken))[master.Id];
        var nsNoMap = await _db.NoteSheetInfo
            .AsNoTracking()
            .Where(n => srcIds.Contains(n.NoteSheetId))
            .Select(n => new { n.NoteSheetId, n.NoteSheetNo })
            .ToDictionaryAsync(n => n.NoteSheetId, n => n.NoteSheetNo, cancellationToken);
        var nsNos = srcIds.Select(i => nsNoMap.TryGetValue(i, out var no) ? no : null).Where(no => !string.IsNullOrEmpty(no)).ToList();

        var details = await _db.PostingOrderDetail
            .AsNoTracking()
            .Where(d => d.PostingOrderMasterId == id && !d.IsDeleted)
            .OrderBy(d => d.Id)
            .ToListAsync(cancellationToken);

        var employeeIds = details.Select(d => d.EmployeeId).Distinct().ToList();
        var employees = await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => employeeIds.Contains(v.EmployeeID))
            .ToListAsync(cancellationToken);
        var empMap = employees.ToDictionary(e => e.EmployeeID);

        // Resolve approval employee name
        string approvalEmpName = null;
        if (master.ApprovalEmployeeId.HasValue)
        {
            approvalEmpName = await _db.VwEmployeeList
                .AsNoTracking()
                .Where(e => e.EmployeeID == master.ApprovalEmployeeId.Value)
                .Select(e => e.FullNameEN)
                .FirstOrDefaultAsync(cancellationToken);
        }

        return new PostingOrderMasterWithDetailsDto
        {
            Id = master.Id,
            PostingOrderNo = master.PostingOrderNo,
            PostingOrderDate = master.PostingOrderDate.ToString("yyyy-MM-dd"),
            PostingType = master.PostingType,
            NoteSheetId = master.NoteSheetId,
            NoteSheetNo = nsNos.Count > 0 ? string.Join(", ", nsNos) : null,
            NoteSheetIds = srcIds,
            RefPostingOrderMasterId = master.RefPostingOrderMasterId,
            ReferenceNumber = master.ReferenceNumber,
            Subject = master.Subject,
            MainText = master.MainText,
            SubText = master.SubText,
            TextType = master.TextType,
            FilesReferences = master.FilesReferences,
            Status = master.Status,
            Remarks = master.Remarks,
            FooterText = master.FooterText,
            CreatedBy = master.CreatedBy,
            CreatedDate = master.CreatedDate,
            ApprovalEmployeeId = master.ApprovalEmployeeId,
            ApprovalEmployeeName = approvalEmpName,
            ApprovalStatus = master.ApprovalStatus,
            ApprovalNote = master.ApprovalNote,
            CancelReason = master.CancelReason,
            ApprovalDate = master.ApprovalDate,
            Details = details.Select(d =>
            {
                empMap.TryGetValue(d.EmployeeId, out var emp);
                return new PostingOrderDetailDto
                {
                    Id = d.Id,
                    EmployeeId = d.EmployeeId,
                    NoteSheetId = d.NoteSheetId ?? master.NoteSheetId,
                    Remarks = d.Remarks,
                    ServiceId = emp?.ServiceId,
                    Rank = emp?.RankName,
                    Corps = emp?.CorpsName,
                    Trade = emp?.TradeName,
                    Name = emp?.FullNameEN,
                    MotherUnit = emp?.MotherUnitName,
                    RabUnit = emp?.MotherUnitName,
                    RabJoingdate = emp?.JoiningDateInRAB?.ToString("yyyy-MM-dd")
                };
            }).ToList()
        };
    }

    public async Task<List<VwNewPostingOrderWithEmployees>> GetPostingOrderEmployeesAsync(int postingOrderMasterId, CancellationToken cancellationToken = default)
    {
        var rows = await _db.VwNewPostingOrderWithEmployees
            .AsNoTracking()
            .Where(v => v.PostingOrderMasterId == postingOrderMasterId)
            .ToListAsync(cancellationToken);

        await InterPostingWorkplaceSnapshots.ApplyToOrdersAsync(_db, rows, cancellationToken);

        // BOTH inter and new posting: RAB-equivalent rank → mother-org rank → mother
        // organisation → trade → service id — exactly the ORDER BY of the note-sheet SPs
        // (sp_GetDraftInterPostingEmployees / sp_GetDraftPostingEmployees), so the order
        // sheet lists its members in the sequence they were approved in. An unmapped
        // rank / missing mother org / missing trade sorts LAST within its group rather
        // than first, which is where a NULL would otherwise land.
        //
        // Mother org groups by the ROOT organisation (Police, Army, …), NOT the leaf
        // posting unit — the view resolves MotherOrgSortOrder to mo_root.
        //
        // Sorted in memory: service id is a string and must order NUMERICALLY (the SPs'
        // TRY_CAST(ServiceId AS BIGINT)), which EF cannot translate. As in T-SQL, a
        // non-numeric id (NULL cast) sorts before numeric ones, then by the raw string.
        return rows
            .OrderBy(v => v.RabRankSortOrder == null)
            .ThenBy(v => v.RabRankSortOrder)
            .ThenBy(v => v.RankSortOrder == null)
            .ThenBy(v => v.RankSortOrder)
            .ThenBy(v => v.MotherOrgSortOrder == null)
            .ThenBy(v => v.MotherOrgSortOrder)
            .ThenBy(v => string.IsNullOrEmpty(v.TradeName))
            .ThenBy(v => v.TradeName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(v => long.TryParse(v.ServiceId, out var n) ? n : (long?)null)
            .ThenBy(v => v.ServiceId, StringComparer.OrdinalIgnoreCase)
            .ThenBy(v => v.PostingOrderDetailId)
            .ToList();
    }

    public async Task<ResultViewModel> ApprovePostingOrderAsync(int id, string approvalNote, string approvedBy, CancellationToken cancellationToken = default)
    {
        var master = await _db.PostingOrderMaster
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Posting Order not found." };
        if (master.ApprovalStatus == rab.Model.Enums.ApprovalStatus.Approve)
            return new ResultViewModel { StatusCode = 400, Description = "Posting Order is already approved." };

        master.ApprovalStatus = rab.Model.Enums.ApprovalStatus.Approve;
        master.ApprovalNote = approvalNote;
        master.ApprovalDate = DateTimeOffset.UtcNow;
        master.LastUpdatedBy = approvedBy ?? "system";
        master.Lastupdate = DateTimeOffset.UtcNow;

        // NEW posting only: the order's members enter "pending for joining" on approval
        // (not on note-sheet approval or when added to the order). Members who already
        // joined (Received) are left untouched.
        // INTER posting: members are already serving — a transfer does NOT make them
        // "pending for joining", so their existing (Serving) status is preserved.
        if (master.PostingType != PostingType.InterPosting)
        {
            var now = DateTimeOffset.UtcNow;
            var memberIds = await _db.PostingOrderDetail
                .Where(d => d.PostingOrderMasterId == id
                         && !d.IsDeleted
                         && (d.JoinStatus == null || d.JoinStatus != rab.Model.Enums.PostingJoinStatus.Received))
                .Select(d => d.EmployeeId)
                .ToListAsync(cancellationToken);
            if (memberIds.Count > 0)
            {
                var emps = await _db.EmployeeInfo
                    .Where(e => memberIds.Contains(e.EmployeeID))
                    .ToListAsync(cancellationToken);
                foreach (var emp in emps)
                {
                    emp.PostingStatus = rab.Models.PostingStatus.PendingForJoining;
                    emp.LastUpdatedBy = approvedBy ?? "system";
                    emp.Lastupdate = now;
                }
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Posting Order approved successfully." };
    }

    public async Task<ResultViewModel> CancelPostingOrderAsync(int id, string cancelReason, string cancelledBy, CancellationToken cancellationToken = default)
    {
        var master = await _db.PostingOrderMaster
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, cancellationToken);
        if (master == null)
            return new ResultViewModel { StatusCode = 404, Description = "Posting Order not found." };
        if (master.ApprovalStatus == rab.Model.Enums.ApprovalStatus.Cancel)
            return new ResultViewModel { StatusCode = 400, Description = "Posting Order is already cancelled." };

        master.ApprovalStatus = rab.Model.Enums.ApprovalStatus.Cancel;
        master.CancelReason = cancelReason;
        master.ApprovalDate = DateTimeOffset.UtcNow;
        master.LastUpdatedBy = cancelledBy ?? "system";
        master.Lastupdate = DateTimeOffset.UtcNow;

        // Cancelling the order pulls every member out of the posting flow — reset their
        // status. New Posting → Supernumerary; Inter Posting (force order) → presently
        // serving. Clear IsSendingNotesheetStatus. Members who already joined (Received)
        // are left untouched.
        var now = DateTimeOffset.UtcNow;
        var isInter = master.PostingType == PostingType.InterPosting;
        var memberIds = await _db.PostingOrderDetail
            .Where(d => d.PostingOrderMasterId == id
                     && !d.IsDeleted
                     && (d.JoinStatus == null || d.JoinStatus != rab.Model.Enums.PostingJoinStatus.Received))
            .Select(d => d.EmployeeId)
            .ToListAsync(cancellationToken);
        if (memberIds.Count > 0)
        {
            var emps = await _db.EmployeeInfo
                .Where(e => memberIds.Contains(e.EmployeeID))
                .ToListAsync(cancellationToken);
            foreach (var emp in emps)
            {
                emp.PostingStatus = isInter
                    ? rab.Models.PostingStatus.Servings
                    : rab.Models.PostingStatus.Supernumerary;
                emp.IsSendingNotesheetStatus = null;
                emp.LastUpdatedBy = cancelledBy ?? "system";
                emp.Lastupdate = now;
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
        return new ResultViewModel { StatusCode = 200, Description = "Posting Order cancelled successfully." };
    }

    private static string ResolveNoteSheetStatus(string currentStatus, string finalApprovalStatus) =>
        (currentStatus, finalApprovalStatus) switch
        {
            ("draft", _)           => "Draft",
            ("initiator", _)       => "Pending - Initiator",
            ("recommender", _)     => "Pending - Recommender",
            ("final_approval", "approve") => "Approved",
            ("final_approval", "cancel")  => "Declined",
            ("final_approval", _)  => "Pending - Final Approval",
            ("cancel", _)          => "Declined",
            _                      => currentStatus ?? "Draft"
        };

    private async Task<Dictionary<int, (string unitName, string wingName, string branchName, string sectionName)>>
        ResolveUnitHierarchiesAsync(IEnumerable<int?> unitIds, CancellationToken ct)
    {
        var result = new Dictionary<int, (string, string, string, string)>();
        var distinctIds = unitIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (distinctIds.Count == 0) return result;

        var allCodes = new Dictionary<int, rab.Models.CommonCode>();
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

    private static string ToBanglaDigits(string input)
    {
        var sb = new System.Text.StringBuilder(input.Length);
        foreach (var c in input)
        {
            if (c >= '0' && c <= '9')
                sb.Append((char)('\u09E6' + (c - '0')));
            else
                sb.Append(c);
        }
        return sb.ToString();
    }
}
