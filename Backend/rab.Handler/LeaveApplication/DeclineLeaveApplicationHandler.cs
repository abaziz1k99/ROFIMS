using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Interfaces;
using ViewModels;
using Commands.LeaveApplication;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.LeaveApplication
{
    public class DeclineLeaveApplicationHandler : IRequestHandler<DeclineLeaveApplication, ResultViewModel>
    {
        private readonly IEmployeePersonalServiceOverviewQuery _overviewQuery;
        private readonly Entity _db;

        public DeclineLeaveApplicationHandler(IEmployeePersonalServiceOverviewQuery overviewQuery, Entity db)
        {
            _overviewQuery = overviewQuery;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(DeclineLeaveApplication request, CancellationToken cancellationToken)
        {
            var entity = await _db.LeaveApplication
                .Include(x => x.Recommenders)
                .FirstOrDefaultAsync(x => x.LeaveApplicationId == request.LeaveApplicationId, cancellationToken);
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Leave application not found." };
            if (entity.LeaveApplicationStatusId == 3)
                return new ResultViewModel { StatusCode = 400, Description = "Application is already approved." };
            if (entity.LeaveApplicationStatusId == 4)
                return new ResultViewModel { StatusCode = 400, Description = "Application is already declined." };

            var pendingRecommender = entity.Recommenders
                .Where(r => r.Status == 1)
                .OrderBy(r => r.SequenceNo)
                .FirstOrDefault();

            // Authorization: only the current step (recommender or final approver) can decline.
            if (pendingRecommender != null)
            {
                if (pendingRecommender.EmployeeId != request.EmployeeId)
                    return new ResultViewModel { StatusCode = 403, Description = "You are not the current recommender for this application." };
                pendingRecommender.Status = 3; // Declined
                pendingRecommender.RemarkText = request.Remark ?? "";
                pendingRecommender.ActionedDate = DateTimeOffset.UtcNow;

                // Re-stamp the recommender's snapshot at action time — same rationale as approve.
                await ReStampRecommenderSnapshotAsync(entity, pendingRecommender, cancellationToken);
            }
            else if (entity.FinalApproverId.HasValue && entity.FinalApproverId.Value != request.EmployeeId)
            {
                return new ResultViewModel { StatusCode = 403, Description = "You are not the final approver for this application." };
            }
            else
            {
                // Final approver is the one declining — re-stamp their snapshot.
                var approverOverview = await _overviewQuery.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
                entity.FinalApproverSnapshotJson = LeaveApplicationSnapshotSerializer.Serialize(approverOverview.ToSnapshot());
            }

            entity.LeaveApplicationStatusId = 4; // Declined
            entity.DeclinedByEmployeeId = request.EmployeeId;
            entity.DeclinedDate = DateOnly.FromDateTime(DateTime.Today);
            entity.Remark = request.Remark ?? entity.Remark;
            entity.LastUpdatedBy = "Decliner";
            entity.Lastupdate = DateTimeOffset.UtcNow;

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
                return new ResultViewModel { StatusCode = 200, Description = "Leave application declined." };
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return new ResultViewModel { StatusCode = 500, Description = $"Decline failed: {detail}" };
            }
        }

        /// <summary>Re-stamps the actioning recommender's snapshot entry; mirrors ApproveLeaveApplicationHandler.</summary>
        private async Task ReStampRecommenderSnapshotAsync(rab.Models.LeaveApplication entity, rab.Models.LeaveApplicationRecommender actor, CancellationToken cancellationToken)
        {
            var entries = LeaveApplicationSnapshotSerializer.DeserializeRecommenders(entity.RecommendersSnapshotJson);
            var ov = await _overviewQuery.GetByEmployeeIdAsync(actor.EmployeeId, cancellationToken);
            var fresh = ov.ToSnapshot() ?? new EmployeeSnapshotIds();
            var existing = entries.FirstOrDefault(e => e.SequenceNo == actor.SequenceNo);
            if (existing == null)
            {
                entries.Add(new RecommenderSnapshotEntry
                {
                    SequenceNo = actor.SequenceNo,
                    EmployeeId = actor.EmployeeId,
                    RankId = fresh.RankId,
                    RABUnitId = fresh.RABUnitId,
                    CorpsId = fresh.CorpsId,
                    AppointmentId = fresh.AppointmentId,
                    DecorationId = fresh.DecorationId,
                    ProfQualId = fresh.ProfQualId
                });
            }
            else
            {
                existing.EmployeeId = actor.EmployeeId;
                existing.RankId = fresh.RankId;
                existing.RABUnitId = fresh.RABUnitId;
                existing.CorpsId = fresh.CorpsId;
                existing.AppointmentId = fresh.AppointmentId;
                existing.DecorationId = fresh.DecorationId;
                existing.ProfQualId = fresh.ProfQualId;
            }
            entity.RecommendersSnapshotJson = LeaveApplicationSnapshotSerializer.Serialize(entries.OrderBy(e => e.SequenceNo).ToList());
        }
    }
}
