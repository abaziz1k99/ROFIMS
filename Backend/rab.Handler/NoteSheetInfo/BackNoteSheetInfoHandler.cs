using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetInfo;
using rab.Models;
using rab.Model.Enums;

namespace Handler.NoteSheetInfo
{
    /// <summary>Send the note sheet back one step for revision.</summary>
    public class BackNoteSheetInfoHandler : IRequestHandler<BackNoteSheetInfo, ResultViewModel>
    {
        private readonly INoteSheetInfo inotesheetinfo;
        private readonly INoteSheetBackHistory inoteSheetBackHistory;
        private readonly INoteSheetApprovalNotifier _approvalNotifier;

        public BackNoteSheetInfoHandler(INoteSheetInfo inotesheetinfo, INoteSheetBackHistory inoteSheetBackHistory, INoteSheetApprovalNotifier approvalNotifier)
        {
            this.inotesheetinfo        = inotesheetinfo;
            this.inoteSheetBackHistory = inoteSheetBackHistory;
            _approvalNotifier          = approvalNotifier;
        }

        public async Task<ResultViewModel> Handle(BackNoteSheetInfo request, CancellationToken cancellationToken)
        {
            var list   = await inotesheetinfo.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId);
            var entity = list.FirstOrDefault();
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Note sheet not found." };

            if (entity.CurrentStatus == NoteSheetCurrentStatus.Draft ||
                entity.CurrentStatus == NoteSheetCurrentStatus.Cancel)
                return new ResultViewModel { StatusCode = 400, Description = $"Cannot send back a note sheet with status '{entity.CurrentStatus}'." };

            if (string.IsNullOrWhiteSpace(request.Remark))
                return new ResultViewModel { StatusCode = 400, Description = "A remark is required when sending back a note sheet." };

            var fromStatus = entity.CurrentStatus;   // capture before mutation

            // ── Initiator → back to Draft ─────────────────────────────────────
            if (entity.CurrentStatus == NoteSheetCurrentStatus.Initiator)
            {
                entity.CurrentStatus   = NoteSheetCurrentStatus.Draft;
                entity.InitiatorStatus = ApprovalStatus.Pending;
                entity.InitiatorSignatorySnapshot = null;   // re-opened → will be re-frozen on next approve
            }

            // ── Recommender → back one step ──────────────────────────────────
            // Step back to the PREVIOUS recommender if there is one; only the first recommender
            // backs to the Initiator. (Previously it jumped straight to the Initiator, skipping
            // earlier recommenders — which is not step-by-step.)
            else if (entity.CurrentStatus == NoteSheetCurrentStatus.Recommender)
            {
                var recommenders = ParseRecommenders(entity.RecommendersJson);
                var ordered = recommenders.OrderBy(r => r.RecomenderNo).ToList();
                var curIdx = ordered.FindIndex(r => r.RecomenderStatus == ApprovalStatus.Pending);

                if (curIdx > 0)
                {
                    // Re-open the previous recommender; stay at the Recommender stage.
                    ordered[curIdx - 1].RecomenderStatus    = ApprovalStatus.Pending;
                    ordered[curIdx - 1].SignatorySnapshot   = null;   // re-opened → re-freeze on next approve
                    entity.RecommendersJson = JsonSerializer.Serialize(ordered);
                }
                else
                {
                    // First recommender is current (or none pending) → previous step is the Initiator.
                    entity.CurrentStatus   = NoteSheetCurrentStatus.Initiator;
                    entity.InitiatorStatus = ApprovalStatus.Pending;
                    entity.InitiatorSignatorySnapshot = null;
                }
            }

            // ── Final Approval → back to Recommender (or Initiator) ───────────
            else if (entity.CurrentStatus == NoteSheetCurrentStatus.FinalApproval)
            {
                entity.FinalApprovalStatus = ApprovalStatus.Pending;
                entity.FinalApprovalSignatorySnapshot = null;   // re-opened → re-freeze on next approve

                var recommenders = ParseRecommenders(entity.RecommendersJson);
                if (recommenders.Count > 0)
                {
                    entity.CurrentStatus = NoteSheetCurrentStatus.Recommender;
                    var lastRec = recommenders.OrderByDescending(r => r.RecomenderNo).First();
                    lastRec.RecomenderStatus  = ApprovalStatus.Pending;
                    lastRec.SignatorySnapshot = null;   // re-opened → re-freeze on next approve
                    entity.RecommendersJson  = JsonSerializer.Serialize(recommenders);
                }
                else
                {
                    entity.CurrentStatus   = NoteSheetCurrentStatus.Initiator;
                    entity.InitiatorStatus = ApprovalStatus.Pending;
                    entity.InitiatorSignatorySnapshot = null;
                }
            }

            // ── Set back tracking fields ──────────────────────────────────────
            entity.IsCurrentlyBacked = true;
            entity.LastBackRemark    = request.Remark;
            entity.LastUpdatedBy     = request.LastUpdatedBy;
            entity.Lastupdate        = DateTimeOffset.UtcNow;

            var saveResult = await inotesheetinfo.SaveUpdateAsync(x => x.NoteSheetId == request.NoteSheetId, entity);
            if (saveResult.StatusCode != 200)
                return saveResult;

            // ── Insert history record ─────────────────────────────────────────
            var history = new NoteSheetBackHistory
            {
                NoteSheetId        = entity.NoteSheetId,
                BackedByEmployeeId = request.EmployeeId,
                BackedFromStatus   = fromStatus,
                BackedToStatus     = entity.CurrentStatus,
                BackReason         = request.Remark,
                BackedDate         = DateTimeOffset.UtcNow,
                CreatedBy          = request.LastUpdatedBy
            };
            await inoteSheetBackHistory.SaveAsync(history);

            // Best-effort: notify whoever the note sheet was sent back to (system-generate only).
            // When it went all the way back to Draft there is no approver to notify.
            if (entity.NoteSheetOperationType == NoteSheetOperationType.SystemGenerate
                && (entity.CurrentStatus == NoteSheetCurrentStatus.Initiator
                    || entity.CurrentStatus == NoteSheetCurrentStatus.Recommender
                    || entity.CurrentStatus == NoteSheetCurrentStatus.FinalApproval))
            {
                try { await _approvalNotifier.NotifyCurrentApproverAsync(entity); } catch { /* notification is non-critical */ }
            }

            return saveResult;
        }

        private static List<RecommenderJson> ParseRecommenders(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<RecommenderJson>();
            return JsonSerializer.Deserialize<List<RecommenderJson>>(json) ?? new List<RecommenderJson>();
        }
    }
}
