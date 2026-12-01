using System;
using System.Data;
using Handler.Posting;
using Interfaces;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Commands.PostingReceive;
using rab.Models;
using rab.Model.Enums;
using ViewModels;
using CommonCodeModel = rab.Models.CommonCode;

namespace Handler.PostingReceive;

public class ReceivePostingMembersHandler : IRequestHandler<ReceivePostingMembersRequest, ResultViewModel>
{
    private readonly Entity _db;

    private readonly IHttpContextAccessor _http;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccess;
    private readonly IIdentityUserMemberTypeAccessQuery _memberAccess;

    public ReceivePostingMembersHandler(Entity db, IHttpContextAccessor http,
        IIdentityUserRabUnitAccessQuery rabAccess, IIdentityUserMemberTypeAccessQuery memberAccess)
        => (_db, _http, _rabAccess, _memberAccess) = (db, http, rabAccess, memberAccess);

    public async Task<ResultViewModel> Handle(ReceivePostingMembersRequest request, CancellationToken cancellationToken)
    {
        if (request.Items == null || request.Items.Count == 0 || request.Items.Any(i => i == null || i.PostingReceiveId <= 0))
            return new ResultViewModel { StatusCode = 400, Description = "No valid receive items provided." };
        if (request.Items.Select(i => i.PostingReceiveId).Distinct().Count() != request.Items.Count)
            return new ResultViewModel { StatusCode = 400, Description = "Duplicate receive IDs are not allowed." };
        if (request.Items.Any(i => !DateOnly.TryParseExact(i.JoiningDate, "yyyy-MM-dd", out _) || i.Remarks?.Length > 500))
            return new ResultViewModel { StatusCode = 400, Description = "Provide a valid joining date (yyyy-MM-dd) and remarks of at most 500 characters." };
        var actor = PostingWorkflowAccess.Actor(_http, request.ReceivedBy);
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 100)
            return new ResultViewModel { StatusCode = 400, Description = "A valid receiving user is required." };
        request = request with { ReceivedBy = actor };
        try
        {
            return await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                _db.ChangeTracker.Clear();
                await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
                // Receive locks prevent double joining; employee locks also serialize history ID allocation.
                var ids = request.Items.Select(i => i.PostingReceiveId).OrderBy(i => i).ToList();
                var idList = string.Join(",", ids);
                await _db.Database.ExecuteSqlRawAsync(
                    "SELECT Id FROM dbo.PostingReceive WITH (UPDLOCK, ROWLOCK) WHERE Id IN (SELECT CONVERT(int, value) FROM STRING_SPLIT({0}, ',')) ORDER BY Id", new object[] { idList }, cancellationToken);
                var employeeIds = await _db.PostingReceive.Where(r => ids.Contains(r.Id))
                    .Select(r => r.EmployeeId).Distinct().OrderBy(i => i).ToListAsync(cancellationToken);
                if (employeeIds.Count > 0)
                    await _db.Database.ExecuteSqlRawAsync(
                        "SELECT EmployeeID FROM dbo.EmployeeInfo WITH (UPDLOCK, ROWLOCK) WHERE EmployeeID IN (SELECT CONVERT(int, value) FROM STRING_SPLIT({0}, ',')) ORDER BY EmployeeID", new object[] { string.Join(",", employeeIds) }, cancellationToken);
                var result = await ReceiveLockedAsync(request, cancellationToken);
                if (result.StatusCode == 200) await transaction.CommitAsync(cancellationToken);
                else _db.ChangeTracker.Clear();
                return result;
            });
        }
        catch (Exception)
        {
            _db.ChangeTracker.Clear();
            return new ResultViewModel { StatusCode = 500, Description = "Joining could not be completed. No changes were saved; reload and retry." };
        }
    }

    private async Task<ResultViewModel> ReceiveLockedAsync(ReceivePostingMembersRequest request, CancellationToken cancellationToken)
    {
            var ids = request.Items.Select(i => i.PostingReceiveId).ToList();
            var allRecords = await _db.PostingReceive.Where(pr => ids.Contains(pr.Id)).ToListAsync(cancellationToken);
            if (allRecords.Count != ids.Count)
                return new ResultViewModel { StatusCode = 404, Description = "One or more receive IDs were not found." };
            var records = allRecords.Where(r => r.ReceiveStatus == PostingReceiveStatus.Pending).ToList();
            if (records.GroupBy(r => r.EmployeeId).Any(g => g.Count() > 1))
                return new ResultViewModel { StatusCode = 409, Description = "Join only one posting process per employee in a batch." };
            var completedIds = new List<int>();
            foreach (var completed in allRecords.Where(r => r.ReceiveStatus != PostingReceiveStatus.Pending))
            {
                if (completed.ReceiveStatus != PostingReceiveStatus.Received)
                    return new ResultViewModel { StatusCode = 409, Description = $"Receive {completed.Id} is not pending." };
                // Legacy received rows predate source IDs; classified rows must have complete outputs.
                var historyExists = await _db.PreviousRABServiceInfo.AnyAsync(h => h.EmployeeID == completed.EmployeeId
                    && (h.SourcePostingReceiveId == completed.Id
                        || h.PreviousRABServiceID == completed.JoinedPreviousRABServiceId), cancellationToken);
                var confidentialExists = await _db.AdditionalRemarksInfo.AnyAsync(a => a.SourcePostingReceiveId == completed.Id
                    && a.EmployeeID == completed.EmployeeId && a.IsConfidential, cancellationToken);
                if ((completed.SendingRemarkCapturedAt.HasValue && !historyExists)
                    || (completed.SendingRemarkType == SendingRemarkType.ConfidentialRemark && !confidentialExists))
                    return new ResultViewModel { StatusCode = 409, Description = $"Receive {completed.Id} has inconsistent completion data; review it before retrying." };
                completedIds.Add(completed.Id);
            }


            // Resolve posting type (NewPosting / InterPosting) per record via NoteSheetInfo.
            var noteSheetIds = records
                .Where(r => r.NoteSheetId.HasValue)
                .Select(r => r.NoteSheetId!.Value)
                .Distinct()
                .ToList();

            var noteSheetTypeMap = await _db.NoteSheetInfo
                .Where(ns => noteSheetIds.Contains(ns.NoteSheetId))
                .Select(ns => new { ns.NoteSheetId, ns.NoteSheetType, ns.DraftPostingMasterId, ns.IsDeleted, ns.FinalApprovalStatus, ns.CurrentStatus })
                .ToDictionaryAsync(x => x.NoteSheetId, cancellationToken);

            var orderLines = new Dictionary<int, PostingOrderDetail>();
            foreach (var record in records)
            {
                if (!record.NoteSheetId.HasValue || !noteSheetTypeMap.TryGetValue(record.NoteSheetId.Value, out var sheet)
                    || sheet.IsDeleted || sheet.FinalApprovalStatus != ApprovalStatus.Approve || sheet.CurrentStatus == NoteSheetCurrentStatus.Cancel
                    || sheet.DraftPostingMasterId != record.DraftPostingMasterId
                    || (sheet.NoteSheetType != NoteSheetType.NewPosting && sheet.NoteSheetType != NoteSheetType.InterPosting))
                    return new ResultViewModel { StatusCode = 409, Description = $"Receive {record.Id} has no valid approved source notesheet." };
                var isNew = sheet.NoteSheetType == NoteSheetType.NewPosting;
                var routes = isNew
                    ? new[] { "posting/pending-posting-joining", "posting/pending-joining-transfer-unit" }
                    : new[] { "posting/pending-inter-posting-joining", "posting/pending-inter-joining-transfer-unit" };
                if (!await PostingWorkflowAccess.CanUpdateAsync(_db, _http, routes, cancellationToken))
                    return new ResultViewModel { StatusCode = 403, Description = "You do not have permission to join these members." };
                var lines = await (from d in _db.PostingOrderDetail
                    join m in _db.PostingOrderMaster on d.PostingOrderMasterId equals m.Id
                    where d.EmployeeId == record.EmployeeId && !d.IsDeleted && !m.IsDeleted
                        && (d.NoteSheetId ?? m.NoteSheetId) == record.NoteSheetId
                        && m.ApprovalStatus == ApprovalStatus.Approve
                        && (isNew ? (m.PostingType == PostingType.NewPosting || m.PostingType == "New")
                                  : (m.PostingType == PostingType.InterPosting || m.PostingType == "Inter"))
                    select d).ToListAsync(cancellationToken);
                if (lines.Count != 1 || lines[0].JoinStatus == PostingJoinStatus.Cancel || lines[0].JoinStatus == PostingJoinStatus.Received)
                    return new ResultViewModel { StatusCode = 409, Description = $"Receive {record.Id} must have exactly one active, approved, pending order line." };
                orderLines[record.Id] = lines[0];
                {
                    var error = SendingRemarkType.Validate(record.SendingRemark, record.SendingRemarkType);
                    if (error != null || (record.SendingRemarkType != null && !record.SendingRemarkCapturedAt.HasValue))
                        return new ResultViewModel { StatusCode = 409, Description = $"Receive {record.Id} has invalid saved remark data." };
                }
            }
            var currentUserId = PostingWorkflowAccess.UserId(_http);
            if (!string.IsNullOrWhiteSpace(currentUserId) && records.Count > 0)
            {
                var allowedIds = new HashSet<int>();
                foreach (var type in records.Select(r => noteSheetTypeMap[r.NoteSheetId.Value].NoteSheetType).Distinct())
                {
                    var scoped = await GetPendingPostingJoiningHandler.BuildScopedQueryAsync(
                        _db, _rabAccess, _memberAccess, type, currentUserId, false, cancellationToken);
                    foreach (var id in await scoped.Where(v => ids.Contains(v.PostingReceiveId))
                        .Select(v => v.PostingReceiveId).ToListAsync(cancellationToken)) allowedIds.Add(id);
                }
                if (records.Any(r => !allowedIds.Contains(r.Id)))
                    return new ResultViewModel { StatusCode = 403, Description = "One or more members are outside your joining access." };
            }

            var now = DateTimeOffset.UtcNow;

            // Pre-resolve CommonCode hierarchy for all TransferRabUnitId values
            var transferUnitIds = records
                .Where(r => r.TransferRabUnitId.HasValue)
                .Select(r => r.TransferRabUnitId!.Value)
                .Distinct()
                .ToList();
            var hierarchyMap = await ResolveRabHierarchyAsync(transferUnitIds, cancellationToken);

            foreach (var record in records)
            {
                var item = request.Items.FirstOrDefault(i => i.PostingReceiveId == record.Id);
                if (item == null) continue;

                var postingType = noteSheetTypeMap[record.NoteSheetId.Value].NoteSheetType;
                var isNewPosting = postingType == NoteSheetType.NewPosting;

                record.ReceiveStatus = PostingReceiveStatus.Received;
                record.ReceivedBy = request.ReceivedBy;
                record.ReceivedDate = now;
                record.LastUpdatedBy = request.ReceivedBy;
                record.Lastupdate = now;
                record.Remarks = SendingRemarkType.Normalize(item.Remarks);

                orderLines[record.Id].JoinStatus = PostingJoinStatus.Received;

                DateOnly? joiningDate = null;
                if (!string.IsNullOrWhiteSpace(item.JoiningDate) && DateOnly.TryParse(item.JoiningDate, out var parsed))
                {
                    joiningDate = parsed;
                    record.JoiningDate = joiningDate;
                }

                // Get employee info for current appointment
                var employee = await _db.EmployeeInfo
                    .FirstOrDefaultAsync(e => e.EmployeeID == record.EmployeeId, cancellationToken);

                // Resolve hierarchy fields from CommonCode parent chain
                var hierarchy = record.TransferRabUnitId.HasValue
                    && hierarchyMap.TryGetValue(record.TransferRabUnitId.Value, out var h)
                    ? h : default;

                await PostingJoiningHistory.ApplyAsync(_db, record, joiningDate.Value,
                    item.Remarks, employee?.Appointment, hierarchy, request.ReceivedBy, now, cancellationToken);

                if (record.SendingRemarkType == SendingRemarkType.ConfidentialRemark)
                {
                    _db.AdditionalRemarksInfo.Add(new rab.Models.AdditionalRemarksInfo
                    {
                        EmployeeID = record.EmployeeId,
                        SourcePostingReceiveId = record.Id,
                        AdditionalRemarks = record.SendingRemark.Trim(),
                        IsConfidential = true,
                        CreatedBy = request.ReceivedBy,
                        CreatedDate = now,
                        LastUpdatedBy = request.ReceivedBy,
                        Lastupdate = now
                    });
                }

                // Update employee PostingStatus to Servings and reset IsSendingNotesheetStatus
                if (employee != null)
                {
                    employee.PostingStatus = rab.Models.PostingStatus.Servings;
                    employee.IsSendingNotesheetStatus = null;
                    if (isNewPosting)
                    {
                        employee.SendingRemark = null;
                        employee.SendingRemarkType = null;
                    }
                    else
                    {
                        employee.InterPostingRemark = null;
                        employee.InterPostingRemarkType = null;
                    }
                    employee.LastUpdatedBy = request.ReceivedBy;
                    employee.Lastupdate = now;
                }

                // The member may have been marked Absent while awaiting joining
                // (transfer-unit pending pages — New AND Inter). Joining ends the
                // absence: deactivate any active Absent status and record a
                // Back From Absent entry (linked via AbsentPresentStatusID).
                var joinedOn = joiningDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
                var activeAbsents = await _db.PresentStatusInfo
                    .Where(p => p.EmployeeID == record.EmployeeId
                             && p.IsActive
                             && p.PresentStatusType == PresentStatusType.Absent)
                    .ToListAsync(cancellationToken);
                foreach (var abs in activeAbsents)
                {
                    abs.IsActive = false;
                    abs.LastUpdatedBy = request.ReceivedBy;
                    abs.Lastupdate = now;

                    // Inactive audit row, same shape as emp-present-status's
                    // "Back From Absent" (an active OnDuty is ensured below).
                    _db.PresentStatusInfo.Add(new rab.Models.PresentStatusInfo
                    {
                        EmployeeID = record.EmployeeId,
                        PresentStatusType = PresentStatusType.BackFromAbsent,
                        Dated = joinedOn,
                        ProfileShift = false,
                        AbsentPresentStatusID = abs.PresentStatusID,
                        BackFromAbsentDate = joinedOn,
                        IsActive = false,
                        CreatedBy = request.ReceivedBy,
                        CreatedDate = now,
                        LastUpdatedBy = request.ReceivedBy,
                        Lastupdate = now
                    });
                }

                if (isNewPosting)
                {
                    // For New Posting: add a PresentStatusInfo row with "OnDuty" (Active)
                    // so the employee shows up on emp-present-status as currently on duty.
                    _db.PresentStatusInfo.Add(new rab.Models.PresentStatusInfo
                    {
                        EmployeeID = record.EmployeeId,
                        PresentStatusType = PresentStatusType.OnDuty,
                        Dated = joinedOn,
                        ProfileShift = false,
                        TransferredUnitID = record.TransferRabUnitId,
                        IsActive = true,
                        CreatedBy = request.ReceivedBy,
                        CreatedDate = now,
                        LastUpdatedBy = request.ReceivedBy,
                        Lastupdate = now
                    });
                }
                else if (activeAbsents.Count > 0)
                {
                    // Inter Posting after an absence: restore duty like emp-present-status's
                    // Back From Absent — reactivate the latest OnDuty row if it's inactive,
                    // or insert a fresh active one when none exists.
                    var onDuty = await _db.PresentStatusInfo
                        .Where(p => p.EmployeeID == record.EmployeeId
                                 && p.PresentStatusType == PresentStatusType.OnDuty)
                        .OrderByDescending(p => p.PresentStatusID)
                        .FirstOrDefaultAsync(cancellationToken);
                    if (onDuty != null)
                    {
                        if (!onDuty.IsActive)
                        {
                            onDuty.IsActive = true;
                            onDuty.LastUpdatedBy = request.ReceivedBy;
                            onDuty.Lastupdate = now;
                        }
                    }
                    else
                    {
                        _db.PresentStatusInfo.Add(new rab.Models.PresentStatusInfo
                        {
                            EmployeeID = record.EmployeeId,
                            PresentStatusType = PresentStatusType.OnDuty,
                            Dated = joinedOn,
                            ProfileShift = false,
                            TransferredUnitID = record.TransferRabUnitId,
                            IsActive = true,
                            CreatedBy = request.ReceivedBy,
                            CreatedDate = now,
                            LastUpdatedBy = request.ReceivedBy,
                            Lastupdate = now
                        });
                    }
                }
            }

            await _db.SaveChangesAsync(cancellationToken);

            return new ResultViewModel
            {
                StatusCode = 200,
                Description = $"{records.Count} member(s) received successfully. {completedIds.Count} already received (skipped).",
                Data = new { ReceivedIds = records.Select(r => r.Id).ToArray(), AlreadyReceivedIds = completedIds }
            };
    }

    /// <summary>
    /// Walks up the CommonCode parent chain for each unit ID and classifies
    /// nodes by CodeType into the RAB organisational hierarchy fields.
    /// </summary>
    private async Task<Dictionary<int, (int? RabUnitCodeId, int? RabWingCodeId, int? RabBranchCodeId,
        int? RabSubBranchCodeId, int? RabSectionCodeId, int? RabSubSectionCodeId)>>
        ResolveRabHierarchyAsync(List<int> unitIds, CancellationToken ct)
    {
        var result = new Dictionary<int, (int?, int?, int?, int?, int?, int?)>();
        if (unitIds.Count == 0) return result;

        // Load all CommonCode nodes in the ancestor chains
        var allCodes = new Dictionary<int, CommonCodeModel>();
        var toLoad = new HashSet<int>(unitIds);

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

        foreach (var startId in unitIds)
        {
            int? rabUnit = null, wing = null, branch = null, subBranch = null, section = null, subSection = null;
            var currentId = (int?)startId;
            var visited = new HashSet<int>();

            while (currentId.HasValue && allCodes.TryGetValue(currentId.Value, out var code) && visited.Add(currentId.Value))
            {
                _ = code.CodeType?.Trim() switch
                {
                    CommonCodeType.RabUnit or CommonCodeType.RABUNIT => rabUnit = code.CodeId,
                    CommonCodeType.RabWing       => wing = code.CodeId,
                    CommonCodeType.RabBranch      => branch = code.CodeId,
                    CommonCodeType.RabSubBranch   => subBranch = code.CodeId,
                    CommonCodeType.RabSection     => section = code.CodeId,
                    CommonCodeType.RabSubSection  => subSection = code.CodeId,
                    _ => null
                };

                currentId = code.ParentCodeId;
            }

            result[startId] = (rabUnit, wing, branch, subBranch, section, subSection);
        }

        return result;
    }
}
