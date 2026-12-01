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
using rab.Models;
using rab.Model.Enums;

namespace Handler.NoteSheetInfo
{
    /// <summary>Cancel (decline) the note sheet at whichever workflow step it is currently on.</summary>
    public class DeclineNoteSheetInfoHandler : IRequestHandler<DeclineNoteSheetInfo, ResultViewModel>
    {
        private readonly INoteSheetInfo inotesheetinfo;
        private readonly Entity _db;

        public DeclineNoteSheetInfoHandler(INoteSheetInfo inotesheetinfo, Entity db)
        {
            this.inotesheetinfo = inotesheetinfo;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(DeclineNoteSheetInfo request, CancellationToken cancellationToken)
        {
            var list   = await inotesheetinfo.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId);
            var entity = list.FirstOrDefault();
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Note sheet not found." };

            if (entity.CurrentStatus == NoteSheetCurrentStatus.Draft)
                return new ResultViewModel { StatusCode = 400, Description = "Draft note sheets cannot be cancelled through this action." };
            if (entity.CurrentStatus == NoteSheetCurrentStatus.Cancel)
                return new ResultViewModel { StatusCode = 400, Description = "Note sheet is already cancelled." };

            // ── Initiator cancels ─────────────────────────────────────────────
            if (entity.CurrentStatus == NoteSheetCurrentStatus.Initiator)
            {
                entity.InitiatorStatus       = ApprovalStatus.Cancel;
                entity.InitiatorCancelRemark = request.Remark;
            }

            // ── Recommender cancels ───────────────────────────────────────────
            else if (entity.CurrentStatus == NoteSheetCurrentStatus.Recommender)
            {
                var recommenders = ParseRecommenders(entity.RecommendersJson);
                var rec = recommenders
                    .OrderBy(r => r.RecomenderNo)
                    .FirstOrDefault(r => r.RecomenderStatus == ApprovalStatus.Pending);

                if (rec == null)
                    return new ResultViewModel { StatusCode = 400, Description = "No pending recommender found." };

                rec.RecomenderStatus       = ApprovalStatus.Cancel;
                rec.RecomenderCancelRemark = request.Remark;
                entity.RecommendersJson    = JsonSerializer.Serialize(recommenders);
            }

            // ── Final approver cancels ────────────────────────────────────────
            else if (entity.CurrentStatus == NoteSheetCurrentStatus.FinalApproval)
            {
                entity.FinalApprovalStatus       = ApprovalStatus.Cancel;
                entity.FinalApprovalCancelRemark = request.Remark;
            }

            entity.CurrentStatus = NoteSheetCurrentStatus.Cancel;
            entity.LastUpdatedBy = request.LastUpdatedBy;
            entity.Lastupdate    = DateTimeOffset.UtcNow;

            // Cancelling the note-sheet takes its members out of the posting flow:
            // revert their status (New → Supernumerary, Inter → Servings) and clear
            // IsSendingNotesheetStatus + remarks. The draft detail rows are kept so the
            // cancelled note-sheet still shows its members.
            if (entity.DraftPostingMasterId.HasValue && entity.DraftPostingMasterId.Value > 0)
            {
                var isInter = entity.NoteSheetType == rab.Model.Enums.NoteSheetType.InterPosting;
                List<int> employeeIds;

                if (isInter)
                {
                    employeeIds = await _db.DraftInterPostingDetail
                        .Where(d => d.DraftInterPostingMasterId == entity.DraftPostingMasterId.Value)
                        .Select(d => d.EmployeeId)
                        .Distinct()
                        .ToListAsync(cancellationToken);
                }
                else
                {
                    employeeIds = await _db.DraftPostingDetail
                        .Where(d => d.DraftPostingMasterId == entity.DraftPostingMasterId.Value)
                        .Select(d => d.EmployeeId)
                        .Distinct()
                        .ToListAsync(cancellationToken);
                }

                if (employeeIds.Count > 0)
                {
                    var employees = await _db.EmployeeInfo
                        .Where(e => employeeIds.Contains(e.EmployeeID))
                        .ToListAsync(cancellationToken);
                    foreach (var emp in employees)
                    {
                        emp.IsSendingNotesheetStatus = null;
                        emp.SendingRemark = null;
                        emp.SendingRemarkType = null;
                        emp.InterPostingRemark = null;
                        emp.InterPostingRemarkType = null;
                        emp.PostingStatus             = isInter
                            ? rab.Models.PostingStatus.Servings
                            : rab.Models.PostingStatus.Supernumerary;
                    }
                }

                await _db.SaveChangesAsync(cancellationToken);
            }

            return await inotesheetinfo.UpdateAsync(entity);
        }

        private static List<RecommenderJson> ParseRecommenders(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<RecommenderJson>();
            return JsonSerializer.Deserialize<List<RecommenderJson>>(json) ?? new List<RecommenderJson>();
        }
    }
}
