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
    public class InsertLeaveApplicationHandler : IRequestHandler<InsertLeaveApplication, ResultViewModel>
    {
        private readonly ILeaveApplication _repo;
        private readonly ILeaveInfo _leaveInfoRepo;
        private readonly ILeaveCardNumberConfig _leaveCardNumberConfig;
        private readonly IEmployeePersonalServiceOverviewQuery _overviewQuery;
        private readonly Entity _db;

        public InsertLeaveApplicationHandler(ILeaveApplication repo, ILeaveInfo leaveInfoRepo, ILeaveCardNumberConfig leaveCardNumberConfig, IEmployeePersonalServiceOverviewQuery overviewQuery, Entity db)
        {
            _repo = repo;
            _leaveInfoRepo = leaveInfoRepo;
            _leaveCardNumberConfig = leaveCardNumberConfig;
            _overviewQuery = overviewQuery;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(InsertLeaveApplication request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            if (model.LeaveApplicationId != 0)
                return new ResultViewModel { StatusCode = 400, Description = "Use update for existing record." };
            if (model.LeaveApplicationStatusId == 0)
                model.LeaveApplicationStatusId = 1; // Draft

            if (string.IsNullOrWhiteSpace(model.ProcessType))
                return new ResultViewModel { StatusCode = 400, Description = "ProcessType is required." };
            var pt = model.ProcessType.Trim().ToLowerInvariant();
            if (pt != "automatic" && pt != "manual")
                return new ResultViewModel { StatusCode = 400, Description = "ProcessType must be 'automatic' or 'manual'." };
            model.ProcessType = pt;

            var details = model.LeaveDetails?.ToList() ?? new List<LeaveApplicationDetail>();
            if (details.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "At least one leave row is required." };
            var detailValidation = ValidateAndNormalizeDetails(details);
            if (detailValidation != null)
                return detailValidation;

            // Persist normalized rows back on the parent.
            model.LeaveDetails = details;

            // Summary fields (kept on parent for backward compatibility with list/filter views).
            var firstRow = details.OrderBy(d => d.SequenceNo).First();
            model.LeaveTypeId = firstRow.LeaveTypeId;
            model.FromDate = details.Min(d => d.FromDate);
            model.ToDate = details.Max(d => d.ToDate);

            var overlap = await CheckOverlapAsync(model.ApplicantEmployeeId, details, excludeLeaveApplicationId: null);
            if (overlap)
                return new ResultViewModel { StatusCode = 400, Description = "Leave dates overlap with an existing approved or pending application." };

            // Recommenders: stamp sequence + initial Pending status. Manual flow has no chain — drop any.
            if (pt == "manual")
            {
                model.FinalApproverId = null;
                model.Recommenders = null;
            }
            else if (model.Recommenders != null)
            {
                var seq = 1;
                foreach (var r in model.Recommenders.OrderBy(x => x.SequenceNo))
                {
                    r.SequenceNo = seq++;
                    r.Status = 1; // Pending
                    r.ActionedDate = null;
                }
            }

            // Manual + Approved: replicate the post-approval bookkeeping that ApproveLeaveApplicationHandler
            // does for the Automatic flow — assign next certificate number and stamp the approval date.
            // (Apply-page payload sets ApprovedByEmployeeId / ApprovedDate already.)
            var isManualApproved = pt == "manual" && model.LeaveApplicationStatusId == 3;
            if (isManualApproved)
            {
                await AssignCertificateNoAsync(model);
            }

            // Freeze the volatile profile attributes (rank, RABUnit, corps, appointment, decoration,
            // profQual) for every actor on the row — applicant + appliedBy + reliever + each recommender
            // + final approver. This is what makes the historical preview / leave card show the correct
            // values even after the underlying employee is later transferred or promoted.
            await PopulateSnapshotsAsync(model, cancellationToken);

            // Attachments arrive with FileId already set (uploaded via FileInformation flow).
            var saveResult = await _repo.SaveAsync(model);

            // After the parent (and child rows) are persisted, materialize LeaveInfo rows for manual approvals
            // so the leave shows up in the employee's leave history immediately. We refetch the saved entity
            // so we have the assigned LeaveApplicationId to wire LeaveInfo.LeaveApplicationId correctly.
            if (isManualApproved && saveResult?.StatusCode == 200 && saveResult.Data is rab.Models.LeaveApplication saved && saved.LeaveApplicationId > 0)
            {
                // Detail rows were saved transitively via the parent — refetch to get the persisted child rows
                // with their assigned PKs before building LeaveInfo.
                var fresh = await _db.LeaveApplication.AsNoTracking()
                    .Include(x => x.LeaveDetails)
                    .FirstOrDefaultAsync(x => x.LeaveApplicationId == saved.LeaveApplicationId, cancellationToken);
                if (fresh != null)
                    await CreateLeaveInfoOnApprovalAsync(fresh);
            }
            return saveResult;
        }

        /// <summary>
        /// Resolves snapshot ids from vw_EmployeePersonalServiceOverview for every actor on the
        /// application and writes the three JSON columns. Static actors (applicant + appliedBy +
        /// reliever) go in ActorsSnapshotJson; recommenders go in RecommendersSnapshotJson keyed
        /// by SequenceNo; final approver goes in FinalApproverSnapshotJson.
        /// </summary>
        private async Task PopulateSnapshotsAsync(rab.Models.LeaveApplication model, CancellationToken cancellationToken)
        {
            // Resolve once per distinct EmployeeId — the same person can appear in more than one role.
            var ids = new HashSet<int>();
            if (model.ApplicantEmployeeId > 0) ids.Add(model.ApplicantEmployeeId);
            if (model.AppliedByEmployeeId > 0) ids.Add(model.AppliedByEmployeeId);
            if (model.RelieverEmployeeId.HasValue && model.RelieverEmployeeId.Value > 0) ids.Add(model.RelieverEmployeeId.Value);
            if (model.FinalApproverId.HasValue && model.FinalApproverId.Value > 0) ids.Add(model.FinalApproverId.Value);
            if (model.Recommenders != null)
            {
                foreach (var r in model.Recommenders) if (r.EmployeeId > 0) ids.Add(r.EmployeeId);
            }
            var snapshotByEmployee = new Dictionary<int, EmployeeSnapshotIds>();
            foreach (var empId in ids)
            {
                var ov = await _overviewQuery.GetByEmployeeIdAsync(empId, cancellationToken);
                snapshotByEmployee[empId] = ov.ToSnapshot();
            }

            EmployeeSnapshotIds Lookup(int? empId) => empId.HasValue && snapshotByEmployee.TryGetValue(empId.Value, out var s) ? s : null;

            var actors = new ActorsSnapshotEnvelope
            {
                Applicant = Lookup(model.ApplicantEmployeeId),
                AppliedBy = Lookup(model.AppliedByEmployeeId),
                Reliever = Lookup(model.RelieverEmployeeId)
            };
            model.ActorsSnapshotJson = LeaveApplicationSnapshotSerializer.Serialize(actors);

            if (model.Recommenders != null && model.Recommenders.Count > 0)
            {
                var entries = new List<RecommenderSnapshotEntry>();
                foreach (var r in model.Recommenders.OrderBy(x => x.SequenceNo))
                {
                    var s = Lookup(r.EmployeeId) ?? new EmployeeSnapshotIds();
                    entries.Add(new RecommenderSnapshotEntry
                    {
                        SequenceNo = r.SequenceNo,
                        EmployeeId = r.EmployeeId,
                        RankId = s.RankId,
                        RABUnitId = s.RABUnitId,
                        CorpsId = s.CorpsId,
                        AppointmentId = s.AppointmentId,
                        DecorationId = s.DecorationId,
                        ProfQualId = s.ProfQualId
                    });
                }
                model.RecommendersSnapshotJson = LeaveApplicationSnapshotSerializer.Serialize(entries);
            }
            else
            {
                model.RecommendersSnapshotJson = null;
            }

            model.FinalApproverSnapshotJson = model.FinalApproverId.HasValue
                ? LeaveApplicationSnapshotSerializer.Serialize(Lookup(model.FinalApproverId))
                : null;
        }

        /// <summary>
        /// Assigns the next certificate number from the singleton LeaveCardNumberConfig — same logic as
        /// ApproveLeaveApplicationHandler. No-op when no config row exists.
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

        /// <summary>One LeaveInfo per detail row, mirroring ApproveLeaveApplicationHandler.</summary>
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

        /// <summary>Sorts rows by FromDate, validates each row and rejects overlapping ranges. Returns null if valid.</summary>
        internal static ResultViewModel ValidateAndNormalizeDetails(List<LeaveApplicationDetail> details)
        {
            for (int i = 0; i < details.Count; i++)
            {
                var d = details[i];
                if (d.LeaveTypeId <= 0)
                    return new ResultViewModel { StatusCode = 400, Description = $"Row {i + 1}: Leave Type is required." };
                if (d.ToDate < d.FromDate)
                    return new ResultViewModel { StatusCode = 400, Description = $"Row {i + 1}: To Date must be on or after From Date." };
                d.Days = d.ToDate.DayNumber - d.FromDate.DayNumber + 1;
            }
            details.Sort((a, b) => a.FromDate.CompareTo(b.FromDate));
            for (int i = 1; i < details.Count; i++)
            {
                if (details[i].FromDate <= details[i - 1].ToDate)
                    return new ResultViewModel { StatusCode = 400, Description = "Leave date ranges cannot overlap." };
            }
            for (int i = 0; i < details.Count; i++)
                details[i].SequenceNo = i + 1;
            return null;
        }

        /// <summary>Returns true if any detail row overlaps with existing approved leave or another pending/approved application for the applicant.</summary>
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
