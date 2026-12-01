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
    public class ApproveLeaveApplicationHandler : IRequestHandler<ApproveLeaveApplication, ResultViewModel>
    {
        private readonly ILeaveInfo _leaveInfoRepo;
        private readonly ILeaveApprovalNotifier _notifier;
        private readonly ILeaveCardNumberConfig _leaveCardNumberConfig;
        private readonly IEmployeePersonalServiceOverviewQuery _overviewQuery;
        private readonly Entity _db;

        public ApproveLeaveApplicationHandler(ILeaveInfo leaveInfoRepo, ILeaveApprovalNotifier notifier, ILeaveCardNumberConfig leaveCardNumberConfig, IEmployeePersonalServiceOverviewQuery overviewQuery, Entity db)
        {
            _leaveInfoRepo = leaveInfoRepo;
            _notifier = notifier;
            _leaveCardNumberConfig = leaveCardNumberConfig;
            _overviewQuery = overviewQuery;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(ApproveLeaveApplication request, CancellationToken cancellationToken)
        {
            var entity = await _db.LeaveApplication
                .Include(x => x.LeaveDetails)
                .Include(x => x.Recommenders)
                .FirstOrDefaultAsync(x => x.LeaveApplicationId == request.LeaveApplicationId, cancellationToken);
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Leave application not found." };
            if (entity.LeaveApplicationStatusId != 2)
                return new ResultViewModel { StatusCode = 400, Description = "Application is not pending approval." };

            var pendingRecommender = entity.Recommenders
                .Where(r => r.Status == 1)
                .OrderBy(r => r.SequenceNo)
                .FirstOrDefault();

            if (pendingRecommender != null)
            {
                // A recommender step is current.
                if (pendingRecommender.EmployeeId != request.EmployeeId)
                    return new ResultViewModel { StatusCode = 403, Description = "You are not the current recommender for this application." };

                pendingRecommender.Status = 2; // Approved
                pendingRecommender.RemarkText = request.Remark ?? "";
                pendingRecommender.ActionedDate = DateTimeOffset.UtcNow;
                entity.LastUpdatedBy = "Recommender";
                entity.Lastupdate = DateTimeOffset.UtcNow;

                // Re-stamp this recommender's snapshot from the live overview at action time so the
                // signature reflects the rank/unit they actually held when they signed (not when the
                // application was originally drafted).
                await ReStampRecommenderSnapshotAsync(entity, pendingRecommender, cancellationToken);

                try
                {
                    await _db.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    var detail = ex.InnerException?.Message ?? ex.Message;
                    return new ResultViewModel { StatusCode = 500, Description = $"Approve failed: {detail}" };
                }

                // Notify next step.
                var nextRecommender = entity.Recommenders
                    .Where(r => r.Status == 1)
                    .OrderBy(r => r.SequenceNo)
                    .FirstOrDefault();
                var nextEmployeeId = nextRecommender?.EmployeeId ?? entity.FinalApproverId;
                if (nextEmployeeId.HasValue)
                {
                    var firstRow = entity.LeaveDetails.OrderBy(d => d.SequenceNo).FirstOrDefault();
                    var fromDate = entity.FromDate ?? firstRow?.FromDate ?? DateOnly.FromDateTime(DateTime.Today);
                    var toDate = entity.ToDate ?? firstRow?.ToDate ?? fromDate;
                    var leaveTypeId = entity.LeaveTypeId ?? firstRow?.LeaveTypeId ?? 0;
                    try
                    {
                        await _notifier.NotifyApproverAsync(entity.LeaveApplicationId, entity.ApplicantEmployeeId, nextEmployeeId, fromDate, toDate, leaveTypeId);
                    }
                    catch { }
                }

                return new ResultViewModel { StatusCode = 200, Description = "Recommender approval recorded." };
            }

            // No pending recommenders — this is the final approver step.
            if (entity.FinalApproverId.HasValue && entity.FinalApproverId.Value != request.EmployeeId)
                return new ResultViewModel { StatusCode = 403, Description = "You are not the final approver for this application." };

            entity.LeaveApplicationStatusId = 3; // Approved
            entity.ApprovedByEmployeeId = request.EmployeeId;
            entity.ApprovedDate = DateOnly.FromDateTime(DateTime.Today);
            if (!string.IsNullOrEmpty(request.Remark))
                entity.Remark = request.Remark;
            entity.LastUpdatedBy = "Approver";
            entity.Lastupdate = DateTimeOffset.UtcNow;

            // Re-stamp the final approver snapshot from the live overview at action time so the
            // certificate signature footer reflects the rank/appointment the approver held when signing.
            var approverOverview = await _overviewQuery.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
            entity.FinalApproverSnapshotJson = LeaveApplicationSnapshotSerializer.Serialize(approverOverview.ToSnapshot());

            // Reserve the next certificate number from the singleton LeaveCardNumberConfig (if configured).
            await AssignCertificateNoAsync(entity);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return new ResultViewModel { StatusCode = 500, Description = $"Approve failed: {detail}" };
            }

            await CreateLeaveInfoOnApprovalAsync(entity);
            return new ResultViewModel { StatusCode = 200, Description = "Leave application approved." };
        }

        /// <summary>
        /// Re-stamps the snapshot entry inside RecommendersSnapshotJson for the recommender who just acted,
        /// matching by SequenceNo. Other entries (still pending or already actioned earlier) are preserved.
        /// </summary>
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

        /// <summary>
        /// Assigns the next certificate number to the application from the singleton LeaveCardNumberConfig.
        /// First approval seeds CurrentId from MinId; thereafter increments by 1. No-op when no config row exists yet.
        /// </summary>
        private async Task AssignCertificateNoAsync(rab.Models.LeaveApplication entity)
        {
            var configs = await _leaveCardNumberConfig.FindAllAsync();
            var config = configs?.FirstOrDefault();
            if (config == null) return;

            var next = config.CurrentId.HasValue ? config.CurrentId.Value + 1 : config.MinId;
            entity.LeaveCertificateNo = next.ToString();
            config.CurrentId = next;
            config.Lastupdate = DateTimeOffset.UtcNow;
            await _leaveCardNumberConfig.UpdateAsync(config);
        }

        /// <summary>Creates one LeaveInfo row per detail row when a multi-row application is approved.</summary>
        private async Task CreateLeaveInfoOnApprovalAsync(rab.Models.LeaveApplication app)
        {
            var existing = await _leaveInfoRepo.FindByConditionAsync(x => x.EmployeeId == app.ApplicantEmployeeId);
            var nextLeaveId = existing.Any() ? existing.Max(x => x.LeaveId) + 1 : 1;
            foreach (var d in app.LeaveDetails.OrderBy(x => x.SequenceNo))
            {
                var leaveInfo = new rab.Models.LeaveInfo
                {
                    EmployeeId = app.ApplicantEmployeeId,
                    LeaveId = nextLeaveId++,
                    LeaveTypeId = d.LeaveTypeId,
                    LeaveApplicationId = app.LeaveApplicationId,
                    FromDate = new DateTimeOffset(d.FromDate.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
                    ToDate = new DateTimeOffset(d.ToDate.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero),
                    Auth = "LeaveApplication",
                    Remarks = app.Remarks ?? "",
                    CreatedBy = app.CreatedBy,
                    CreatedDate = app.CreatedDate,
                    LastUpdatedBy = app.LastUpdatedBy,
                    Lastupdate = app.Lastupdate
                };
                await _leaveInfoRepo.SaveAsync(leaveInfo);
            }
        }
    }
}
