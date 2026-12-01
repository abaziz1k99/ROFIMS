using System;
using System.Collections.Generic;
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
    public class UpdateLeaveApplicationHandler : IRequestHandler<UpdateLeaveApplication, ResultViewModel>
    {
        private readonly ILeaveInfo _leaveInfoRepo;
        private readonly ILeaveCardNumberConfig _leaveCardNumberConfig;
        private readonly IEmployeePersonalServiceOverviewQuery _overviewQuery;
        private readonly Entity _db;

        public UpdateLeaveApplicationHandler(ILeaveInfo leaveInfoRepo, ILeaveCardNumberConfig leaveCardNumberConfig, IEmployeePersonalServiceOverviewQuery overviewQuery, Entity db)
        {
            _leaveInfoRepo = leaveInfoRepo;
            _leaveCardNumberConfig = leaveCardNumberConfig;
            _overviewQuery = overviewQuery;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(UpdateLeaveApplication request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            var existing = await _db.LeaveApplication
                .Include(x => x.LeaveDetails)
                .Include(x => x.Recommenders)
                .Include(x => x.Attachments)
                .FirstOrDefaultAsync(x => x.LeaveApplicationId == model.LeaveApplicationId, cancellationToken);
            if (existing == null)
                return new ResultViewModel { StatusCode = 404, Description = "Leave application not found." };
            // Editable while the chain hasn't acted: Draft (status=1), or Pending (status=2) where no
            // recommender has approved/declined and no final approver has stamped a decision. Anything
            // beyond — Approved (3), Declined (4), or Pending with any chain action — is locked.
            var anyRecommenderActed = (existing.Recommenders ?? new List<LeaveApplicationRecommender>())
                .Any(r => r.Status != 1);
            var finalApproverActed = existing.ApprovedByEmployeeId != null
                || existing.DeclinedByEmployeeId != null;
            var canEdit = !anyRecommenderActed && !finalApproverActed
                && (existing.LeaveApplicationStatusId == 1 || existing.LeaveApplicationStatusId == 2);
            if (!canEdit)
                return new ResultViewModel { StatusCode = 400, Description = "This application has already been acted on and cannot be edited." };

            if (string.IsNullOrWhiteSpace(model.ProcessType))
                return new ResultViewModel { StatusCode = 400, Description = "ProcessType is required." };
            var pt = model.ProcessType.Trim().ToLowerInvariant();
            if (pt != "automatic" && pt != "manual")
                return new ResultViewModel { StatusCode = 400, Description = "ProcessType must be 'automatic' or 'manual'." };

            var details = model.LeaveDetails?.ToList() ?? new List<LeaveApplicationDetail>();
            if (details.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "At least one leave row is required." };
            var detailValidation = InsertLeaveApplicationHandler.ValidateAndNormalizeDetails(details);
            if (detailValidation != null)
                return detailValidation;

            var overlap = await CheckOverlapAsync(model.ApplicantEmployeeId, details, model.LeaveApplicationId);
            if (overlap)
                return new ResultViewModel { StatusCode = 400, Description = "Leave dates overlap with an existing approved or pending application." };

            // Manual flow has no approver chain — clear it so stale draft selections don't leak through.
            if (pt == "manual")
            {
                model.FinalApproverId = null;
                model.Recommenders = null;
            }

            // Refresh snapshots for actors whose employee id changed (or were never snapshotted).
            // Applicant + AppliedBy are deliberately preserved unless the underlying employee id swaps;
            // Reliever / FinalApprover / Recommenders are always rebuilt because draft edits are the
            // intended re-stamp point for those.
            await RefreshSnapshotsAsync(existing, model, cancellationToken);

            // Update parent scalar fields.
            existing.ApplicantEmployeeId = model.ApplicantEmployeeId;
            existing.AppliedByEmployeeId = model.AppliedByEmployeeId;
            existing.ProcessType = pt;
            existing.RelieverEmployeeId = model.RelieverEmployeeId;
            existing.AddressDuringLeave = model.AddressDuringLeave;
            existing.Remarks = model.Remarks;
            existing.FinalApproverId = model.FinalApproverId;
            existing.LeaveApplicationStatusId = model.LeaveApplicationStatusId == 0 ? existing.LeaveApplicationStatusId : model.LeaveApplicationStatusId;
            existing.ApprovedByEmployeeId = model.ApprovedByEmployeeId;
            existing.ApprovedDate = model.ApprovedDate;
            existing.DeclinedByEmployeeId = model.DeclinedByEmployeeId;
            existing.DeclinedDate = model.DeclinedDate;
            existing.Remark = model.Remark;
            existing.LastUpdatedBy = string.IsNullOrEmpty(model.LastUpdatedBy) ? existing.LastUpdatedBy : model.LastUpdatedBy;
            existing.Lastupdate = DateTimeOffset.UtcNow;

            // Manual + Approved on a draft transitions the record to a final state, so reserve a certificate
            // number now (matches what ApproveLeaveApplicationHandler does for the Automatic flow).
            var isManualApproved = pt == "manual" && existing.LeaveApplicationStatusId == 3;
            if (isManualApproved && string.IsNullOrEmpty(existing.LeaveCertificateNo))
            {
                await AssignCertificateNoAsync(existing);
            }

            // Summary fields from rows.
            var firstRow = details.OrderBy(d => d.SequenceNo).First();
            existing.LeaveTypeId = firstRow.LeaveTypeId;
            existing.FromDate = details.Min(d => d.FromDate);
            existing.ToDate = details.Max(d => d.ToDate);

            // Replace child rows: delete old, insert new.
            _db.LeaveApplicationDetail.RemoveRange(existing.LeaveDetails);
            _db.LeaveApplicationRecommender.RemoveRange(existing.Recommenders);
            _db.LeaveApplicationAttachment.RemoveRange(existing.Attachments);

            foreach (var d in details)
            {
                _db.LeaveApplicationDetail.Add(new LeaveApplicationDetail
                {
                    LeaveApplicationId = existing.LeaveApplicationId,
                    LeaveTypeId = d.LeaveTypeId,
                    FromDate = d.FromDate,
                    ToDate = d.ToDate,
                    Days = d.Days,
                    SequenceNo = d.SequenceNo
                });
            }

            if (model.Recommenders != null)
            {
                var seq = 1;
                foreach (var r in model.Recommenders.OrderBy(x => x.SequenceNo))
                {
                    _db.LeaveApplicationRecommender.Add(new LeaveApplicationRecommender
                    {
                        LeaveApplicationId = existing.LeaveApplicationId,
                        EmployeeId = r.EmployeeId,
                        SequenceNo = seq++,
                        Status = 1, // Pending — chain restarts on edit
                        RemarkText = null,
                        ActionedDate = null
                    });
                }
            }

            if (model.Attachments != null)
            {
                foreach (var a in model.Attachments)
                {
                    _db.LeaveApplicationAttachment.Add(new LeaveApplicationAttachment
                    {
                        LeaveApplicationId = existing.LeaveApplicationId,
                        FileId = a.FileId
                    });
                }
            }

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return new ResultViewModel { StatusCode = 500, Description = $"Update failed: {detail}" };
            }

            // After persisting, materialize LeaveInfo rows for manual approvals (parallel to ApproveLeaveApplicationHandler).
            if (isManualApproved)
            {
                var fresh = await _db.LeaveApplication.AsNoTracking()
                    .Include(x => x.LeaveDetails)
                    .FirstOrDefaultAsync(x => x.LeaveApplicationId == existing.LeaveApplicationId, cancellationToken);
                if (fresh != null)
                    await CreateLeaveInfoOnApprovalAsync(fresh);
            }

            return new ResultViewModel { StatusCode = 200, Description = "Leave application updated successfully.", Data = new { existing.LeaveApplicationId } };
        }

        /// <summary>
        /// Re-resolves snapshot ids only for actors that changed. Applicant + AppliedBy entries inside
        /// ActorsSnapshotJson are preserved when their employee id is unchanged (so a returned-and-edited
        /// draft keeps the original-submission snapshot). Reliever / FinalApprover / Recommenders always
        /// rebuild because the existing handler treats Draft edits as a chain-restart.
        /// </summary>
        private async Task RefreshSnapshotsAsync(rab.Models.LeaveApplication existing, rab.Models.LeaveApplication incoming, CancellationToken cancellationToken)
        {
            var prevActors = LeaveApplicationSnapshotSerializer.Deserialize<ActorsSnapshotEnvelope>(existing.ActorsSnapshotJson) ?? new ActorsSnapshotEnvelope();

            // Cache one lookup per distinct EmployeeId we'll need.
            var cache = new Dictionary<int, EmployeeSnapshotIds>();
            async Task<EmployeeSnapshotIds> ResolveAsync(int empId)
            {
                if (empId <= 0) return null;
                if (cache.TryGetValue(empId, out var hit)) return hit;
                var ov = await _overviewQuery.GetByEmployeeIdAsync(empId, cancellationToken);
                var snap = ov.ToSnapshot();
                cache[empId] = snap;
                return snap;
            }

            var applicantSnap = (existing.ApplicantEmployeeId == incoming.ApplicantEmployeeId && prevActors.Applicant != null)
                ? prevActors.Applicant
                : await ResolveAsync(incoming.ApplicantEmployeeId);
            var appliedBySnap = (existing.AppliedByEmployeeId == incoming.AppliedByEmployeeId && prevActors.AppliedBy != null)
                ? prevActors.AppliedBy
                : await ResolveAsync(incoming.AppliedByEmployeeId);
            var relieverSnap = incoming.RelieverEmployeeId.HasValue
                ? await ResolveAsync(incoming.RelieverEmployeeId.Value)
                : null;

            existing.ActorsSnapshotJson = LeaveApplicationSnapshotSerializer.Serialize(new ActorsSnapshotEnvelope
            {
                Applicant = applicantSnap,
                AppliedBy = appliedBySnap,
                Reliever = relieverSnap
            });

            existing.FinalApproverSnapshotJson = incoming.FinalApproverId.HasValue
                ? LeaveApplicationSnapshotSerializer.Serialize(await ResolveAsync(incoming.FinalApproverId.Value))
                : null;

            if (incoming.Recommenders != null && incoming.Recommenders.Count > 0)
            {
                var seq = 1;
                var entries = new List<RecommenderSnapshotEntry>();
                foreach (var r in incoming.Recommenders.OrderBy(x => x.SequenceNo))
                {
                    var s = await ResolveAsync(r.EmployeeId) ?? new EmployeeSnapshotIds();
                    entries.Add(new RecommenderSnapshotEntry
                    {
                        SequenceNo = seq++,
                        EmployeeId = r.EmployeeId,
                        RankId = s.RankId,
                        RABUnitId = s.RABUnitId,
                        CorpsId = s.CorpsId,
                        AppointmentId = s.AppointmentId,
                        DecorationId = s.DecorationId,
                        ProfQualId = s.ProfQualId
                    });
                }
                existing.RecommendersSnapshotJson = LeaveApplicationSnapshotSerializer.Serialize(entries);
            }
            else
            {
                existing.RecommendersSnapshotJson = null;
            }
        }

        /// <summary>Same logic as ApproveLeaveApplicationHandler.AssignCertificateNoAsync. No-op when no config row exists.</summary>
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

        /// <summary>One LeaveInfo per detail row, mirroring ApproveLeaveApplicationHandler.</summary>
        private async Task CreateLeaveInfoOnApprovalAsync(rab.Models.LeaveApplication app)
        {
            var existing = await _leaveInfoRepo.FindByConditionAsync(x => x.EmployeeId == app.ApplicantEmployeeId);
            var nextLeaveId = existing.Any() ? existing.Max(x => x.LeaveId) + 1 : 1;
            foreach (var d in app.LeaveDetails.OrderBy(x => x.SequenceNo))
            {
                await _leaveInfoRepo.SaveAsync(new rab.Models.LeaveInfo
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
                });
            }
        }

        private async Task<bool> CheckOverlapAsync(int applicantEmployeeId, List<LeaveApplicationDetail> details, int? excludeLeaveApplicationId)
        {
            var leaveInfoList = await _leaveInfoRepo.FindByConditionAsync(x => x.EmployeeId == applicantEmployeeId);
            foreach (var l in leaveInfoList)
            {
                var from = DateOnly.FromDateTime(l.FromDate.UtcDateTime);
                var to = DateOnly.FromDateTime(l.ToDate.UtcDateTime);
                foreach (var d in details)
                {
                    if (d.FromDate <= to && d.ToDate >= from)
                        return true;
                }
            }

            var otherDetails = await _db.LeaveApplicationDetail.AsNoTracking()
                .Where(x => x.LeaveApplication.ApplicantEmployeeId == applicantEmployeeId
                            && (x.LeaveApplication.LeaveApplicationStatusId == 2 || x.LeaveApplication.LeaveApplicationStatusId == 3)
                            && (excludeLeaveApplicationId == null || x.LeaveApplicationId != excludeLeaveApplicationId.Value))
                .Select(x => new { x.FromDate, x.ToDate })
                .ToListAsync();
            foreach (var od in otherDetails)
            {
                foreach (var d in details)
                {
                    if (d.FromDate <= od.ToDate && d.ToDate >= od.FromDate)
                        return true;
                }
            }
            return false;
        }
    }
}
