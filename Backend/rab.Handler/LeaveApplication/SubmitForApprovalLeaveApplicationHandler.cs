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
    public class SubmitForApprovalLeaveApplicationHandler : IRequestHandler<SubmitForApprovalLeaveApplication, ResultViewModel>
    {
        private readonly ILeaveInfo _leaveInfoRepo;
        private readonly ILeaveApprovalNotifier _notifier;
        private readonly Entity _db;

        public SubmitForApprovalLeaveApplicationHandler(ILeaveInfo leaveInfoRepo, ILeaveApprovalNotifier notifier, Entity db)
        {
            _leaveInfoRepo = leaveInfoRepo;
            _notifier = notifier;
            _db = db;
        }

        public async Task<ResultViewModel> Handle(SubmitForApprovalLeaveApplication request, CancellationToken cancellationToken)
        {
            var entity = await _db.LeaveApplication
                .Include(x => x.LeaveDetails)
                .Include(x => x.Recommenders)
                .FirstOrDefaultAsync(x => x.LeaveApplicationId == request.LeaveApplicationId, cancellationToken);
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Leave application not found." };
            if (entity.LeaveApplicationStatusId != 1)
                return new ResultViewModel { StatusCode = 400, Description = "Only draft applications can be submitted for approval." };
            if (entity.LeaveDetails == null || entity.LeaveDetails.Count == 0)
                return new ResultViewModel { StatusCode = 400, Description = "Cannot submit: no leave rows." };

            var details = entity.LeaveDetails.ToList();
            var overlap = await CheckOverlapAsync(entity.ApplicantEmployeeId, details, entity.LeaveApplicationId);
            if (overlap)
                return new ResultViewModel { StatusCode = 400, Description = "Leave dates overlap with an existing approved or pending application." };

            entity.LeaveApplicationStatusId = 2; // PendingApproval
            entity.LastUpdatedBy = "Submitter";
            entity.Lastupdate = DateTimeOffset.UtcNow;

            // Reset recommender chain to Pending so workflow walks them in order.
            foreach (var r in entity.Recommenders.OrderBy(x => x.SequenceNo))
            {
                r.Status = 1;
                r.ActionedDate = null;
                r.RemarkText = null;
            }

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return new ResultViewModel { StatusCode = 500, Description = $"Submit failed: {detail}" };
            }

            // Notify the current step: first pending recommender, otherwise the final approver.
            var currentStepEmployeeId = entity.Recommenders
                .Where(r => r.Status == 1)
                .OrderBy(r => r.SequenceNo)
                .Select(r => (int?)r.EmployeeId)
                .FirstOrDefault() ?? entity.FinalApproverId;

            if (currentStepEmployeeId.HasValue)
            {
                var firstRow = details.OrderBy(d => d.SequenceNo).First();
                var fromDate = entity.FromDate ?? firstRow.FromDate;
                var toDate = entity.ToDate ?? details.Max(d => d.ToDate);
                var leaveTypeId = entity.LeaveTypeId ?? firstRow.LeaveTypeId;
                try
                {
                    await _notifier.NotifyApproverAsync(entity.LeaveApplicationId, entity.ApplicantEmployeeId, currentStepEmployeeId, fromDate, toDate, leaveTypeId);
                }
                catch
                {
                    // Do not fail the submit if notification fails.
                }
            }

            return new ResultViewModel { StatusCode = 200, Description = "Submitted for approval." };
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
