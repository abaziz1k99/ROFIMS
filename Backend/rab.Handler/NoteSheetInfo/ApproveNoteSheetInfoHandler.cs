using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Interfaces;
using ViewModels;
using Commands.NoteSheetInfo;
using Commands.PostingReceive;
using Handler.Common;
using rab.Models;
using rab.Model.Enums;
using Queries.Posting;

namespace Handler.NoteSheetInfo
{
    public class ApproveNoteSheetInfoHandler : IRequestHandler<ApproveNoteSheetInfo, ResultViewModel>
    {
        private readonly INoteSheetInfo inotesheetinfo;
        private readonly IMediator _mediator;
        private readonly IExBdLeaveApplication _exBdLeaveApplication;
        private readonly INoteSheetApprovalNotifier _approvalNotifier;
        private readonly Entity _db;

        public ApproveNoteSheetInfoHandler(INoteSheetInfo inotesheetinfo, IMediator mediator, IExBdLeaveApplication exBdLeaveApplication, INoteSheetApprovalNotifier approvalNotifier, Entity db)
        {
            this.inotesheetinfo = inotesheetinfo;
            _mediator = mediator;
            _exBdLeaveApplication = exBdLeaveApplication;
            _approvalNotifier = approvalNotifier;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(ApproveNoteSheetInfo request, CancellationToken cancellationToken)
        {
            var list   = await inotesheetinfo.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId);
            var entity = list.FirstOrDefault();
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Note sheet not found." };

            if (entity.CurrentStatus == NoteSheetCurrentStatus.Draft || entity.CurrentStatus == NoteSheetCurrentStatus.Cancel)
                return new ResultViewModel { StatusCode = 400, Description = $"Cannot approve a note sheet with status '{entity.CurrentStatus}'." };

            var now = DateTimeOffset.UtcNow;

            // ── Initiator approves ────────────────────────────────────────────
            if (entity.CurrentStatus == NoteSheetCurrentStatus.Initiator)
            {
                entity.InitiatorStatus        = ApprovalStatus.Approve;
                entity.InitiatorApproveRemark = request.Remark;
                entity.InitiatorApprovedDate  = now;
                // Freeze the initiator's identity as it is at sign time.
                entity.InitiatorSignatorySnapshot = await SignatorySnapshotHelper.BuildJsonAsync(_mediator, entity.InitiatorId, now, cancellationToken);

                var recommenders = ParseRecommenders(entity.RecommendersJson);
                if (recommenders.Count > 0)
                {
                    entity.CurrentStatus = NoteSheetCurrentStatus.Recommender;
                }
                else
                {
                    entity.CurrentStatus       = NoteSheetCurrentStatus.FinalApproval;
                    entity.FinalApprovalStatus = ApprovalStatus.Pending;
                }
            }

            // ── Recommender approves ──────────────────────────────────────────
            else if (entity.CurrentStatus == NoteSheetCurrentStatus.Recommender)
            {
                var recommenders = ParseRecommenders(entity.RecommendersJson);
                var rec = recommenders
                    .OrderBy(r => r.RecomenderNo)
                    .FirstOrDefault(r => r.RecomenderStatus == ApprovalStatus.Pending);

                if (rec == null)
                    return new ResultViewModel { StatusCode = 400, Description = "No pending recommender found." };

                rec.RecomenderStatus        = ApprovalStatus.Approve;
                rec.RecomenderApproveRemark = request.Remark;
                rec.RecomenderApprovedDate  = now;
                // Freeze this recommender's identity as it is at sign time.
                rec.SignatorySnapshot       = await SignatorySnapshotHelper.BuildAsync(_mediator, rec.RecomenderId, now, cancellationToken);
                entity.RecommendersJson     = JsonSerializer.Serialize(recommenders);

                bool allApproved = recommenders.All(r => r.RecomenderStatus == ApprovalStatus.Approve);
                if (allApproved)
                {
                    entity.CurrentStatus       = NoteSheetCurrentStatus.FinalApproval;
                    entity.FinalApprovalStatus = ApprovalStatus.Pending;
                }
            }

            // ── Final approver approves ───────────────────────────────────────
            else if (entity.CurrentStatus == NoteSheetCurrentStatus.FinalApproval)
            {
                if (entity.NoteSheetType == NoteSheetType.InterPosting
                    && entity.DraftPostingMasterId.HasValue
                    && entity.InterPostingWorkplaceSnapshotJson == null)
                {
                    var members = await _mediator.Send(new GetDraftInterPostingEmployeesRequest(
                        entity.DraftPostingMasterId.Value), cancellationToken);
                    entity.InterPostingWorkplaceSnapshotJson = InterPostingWorkplaceSnapshot.Capture(members);
                }
                entity.FinalApprovalStatus       = ApprovalStatus.Approve;
                entity.FinalApprovalRemark       = request.Remark;
                entity.FinalApprovalApprovedDate = now;
                // Freeze the final approver's identity as it is at sign time.
                if (entity.FinalApprovalId is int faId && faId > 0)
                    entity.FinalApprovalSignatorySnapshot = await SignatorySnapshotHelper.BuildJsonAsync(_mediator, faId, now, cancellationToken);
            }

            entity.IsCurrentlyBacked = false;
            entity.LastUpdatedBy     = request.LastUpdatedBy;
            entity.Lastupdate        = now;

            var result = await inotesheetinfo.UpdateAsync(entity);

            // Auto-create PostingReceive records when posting notesheet gets final approval
            if (result.StatusCode == 200
                && entity.FinalApprovalStatus == ApprovalStatus.Approve
                && entity.DraftPostingMasterId.HasValue
                && (entity.NoteSheetType == NoteSheetType.NewPosting || entity.NoteSheetType == NoteSheetType.InterPosting))
            {
                await _mediator.Send(new CreatePostingReceiveRecordsRequest(
                    entity.DraftPostingMasterId.Value,
                    entity.NoteSheetId,
                    request.LastUpdatedBy ?? "system",
                    entity.NoteSheetType ?? NoteSheetType.NewPosting
                ), cancellationToken);
            }

            // Auto-update ExBdLeaveApplication status when ExBDLeave notesheet gets final approval
            if (result.StatusCode == 200
                && entity.FinalApprovalStatus == ApprovalStatus.Approve
                && entity.NoteSheetType == NoteSheetType.ExBDLeave)
            {
                var exBdApps = await _exBdLeaveApplication.FindByConditionAsync(
                    x => x.NoteSheetId == entity.NoteSheetId);
                var exBdApp = exBdApps?.FirstOrDefault();
                if (exBdApp != null)
                {
                    exBdApp.ApplicationStatus = ExBdLeaveStatus.Approved;
                    exBdApp.LastUpdatedBy = request.LastUpdatedBy;
                    exBdApp.Lastupdate = DateTimeOffset.UtcNow;
                    await _exBdLeaveApplication.UpdateAsync(exBdApp);
                }
            }

            // Clearance (General) note sheet approved → mark the involved officers'
            // permanent posting MO records: NoteSheetClearance = true, NSClearanceDate
            // is the note-sheet's final-approval date. Only officer members are updated.
            if (result.StatusCode == 200
                && entity.FinalApprovalStatus == ApprovalStatus.Approve
                && entity.NoteSheetType == NoteSheetType.General
                && entity.NoteSheetSubjectId.HasValue)
            {
                try { await SyncClearanceMoRecordsAsync(entity, cancellationToken); } catch { /* side-effect is non-critical */ }
            }

            // Best-effort: notify the next pending approver of a system-generate note sheet.
            // Skip when the sheet is finished (final approved) or cancelled — there is no next approver.
            if (result.StatusCode == 200
                && entity.NoteSheetOperationType == NoteSheetOperationType.SystemGenerate
                && entity.CurrentStatus != NoteSheetCurrentStatus.Cancel
                && !(entity.CurrentStatus == NoteSheetCurrentStatus.FinalApproval && entity.FinalApprovalStatus == ApprovalStatus.Approve))
            {
                try { await _approvalNotifier.NotifyCurrentApproverAsync(entity); } catch { /* notification is non-critical */ }
            }

            return result;
        }

        private static List<RecommenderJson> ParseRecommenders(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<RecommenderJson>();
            return JsonSerializer.Deserialize<List<RecommenderJson>>(json) ?? new List<RecommenderJson>();
        }

        private async Task SyncClearanceMoRecordsAsync(rab.Models.NoteSheetInfo noteSheet, CancellationToken ct)
        {
            var subject = await _db.NoteSheetSubject.AsNoTracking()
                .Where(s => s.Id == noteSheet.NoteSheetSubjectId!.Value)
                .Select(s => s.SubjectCategory)
                .FirstOrDefaultAsync(ct);
            if (subject != SubjectCategory.Clearance)
                return;

            var refRows = await _db.NoteSheetReferenceEmployee.AsNoTracking()
                .Where(r => r.NoteSheetId == noteSheet.NoteSheetId && r.PostedOutId.HasValue)
                .Select(r => r.PostedOutId!.Value)
                .ToListAsync(ct);
            if (refRows.Count == 0) return;

            // Resolve which of these posted-out records belong to officer members
            // (CommonCode.CodeType = 'EmployeeType', label 'Officer').
            var officerTypeIds = await _db.CommonCode.AsNoTracking()
                .Where(c => c.CodeType == "EmployeeType" && c.Status
                            && c.CodeValueEN != null && c.CodeValueEN.Trim().ToLower() == "officer")
                .Select(c => c.CodeId)
                .ToListAsync(ct);
            if (officerTypeIds.Count == 0) return;
            var officerIdSet = officerTypeIds.ToHashSet();

            var moRecords = await _db.PermanentPostingMORecord
                .Where(r => refRows.Contains(r.Id))
                .ToListAsync(ct);

            bool updated = false;
            var clearanceDate = noteSheet.FinalApprovalApprovedDate.HasValue
                ? DateOnly.FromDateTime(noteSheet.FinalApprovalApprovedDate.Value.UtcDateTime.Date)
                : DateOnly.FromDateTime(DateTime.UtcNow.Date);

            // Lazy-load officer check: prefer a join against EmployeeInfo.MemberType;
            // if MemberType is null/mismatched, skip the row.
            var employeeIds = moRecords.Where(r => r.PostedOutEmployeeId.HasValue)
                                       .Select(r => r.PostedOutEmployeeId!.Value)
                                       .Distinct()
                                       .ToList();
            var officerEmployeeIds = new HashSet<int>();
            if (employeeIds.Count > 0)
            {
                var empMemberTypes = await _db.EmployeeInfo.AsNoTracking()
                    .Where(e => employeeIds.Contains(e.EmployeeID))
                    .Select(e => new { e.EmployeeID, e.MemberType })
                    .ToListAsync(ct);
                foreach (var e in empMemberTypes)
                    if (e.MemberType.HasValue && officerIdSet.Contains(e.MemberType.Value))
                        officerEmployeeIds.Add(e.EmployeeID);
            }

            foreach (var mo in moRecords)
            {
                if (!mo.PostedOutEmployeeId.HasValue) continue;
                if (!officerEmployeeIds.Contains(mo.PostedOutEmployeeId.Value)) continue;

                mo.NoteSheetClearance = true;
                mo.NSClearanceDate = clearanceDate;
                updated = true;
            }

            if (updated)
                await _db.SaveChangesAsync(ct);
        }
    }
}
