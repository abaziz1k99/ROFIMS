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
    /// <summary>
    /// Handles a "Return to applicant" request: validates the requester is the current recommender
    /// or the final approver, appends a row to LeaveApplicationReturnHistory, and resets the
    /// application back to Draft so the applicant can edit and resubmit.
    /// </summary>
    public class ReturnLeaveApplicationHandler : IRequestHandler<ReturnLeaveApplication, ResultViewModel>
    {
        private readonly Entity _db;
        private readonly ILeaveApprovalNotifier _notifier;

        public ReturnLeaveApplicationHandler(Entity db, ILeaveApprovalNotifier notifier)
        {
            _db = db;
            _notifier = notifier;
        }

        public async Task<ResultViewModel> Handle(ReturnLeaveApplication request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
                return new ResultViewModel { StatusCode = 400, Description = "A reason is required when returning the application." };

            var entity = await _db.LeaveApplication
                .Include(x => x.Recommenders)
                .Include(x => x.ReturnHistory)
                .FirstOrDefaultAsync(x => x.LeaveApplicationId == request.LeaveApplicationId, cancellationToken);
            if (entity == null)
                return new ResultViewModel { StatusCode = 404, Description = "Leave application not found." };
            if (entity.LeaveApplicationStatusId != 2)
                return new ResultViewModel { StatusCode = 400, Description = "Only pending applications can be returned." };

            // Authorization: the current pending recommender (lowest SequenceNo with Status=1)
            // OR the final approver (when there are no still-pending recommenders).
            var pendingRecommender = entity.Recommenders
                .Where(r => r.Status == 1)
                .OrderBy(r => r.SequenceNo)
                .FirstOrDefault();

            if (pendingRecommender != null)
            {
                if (pendingRecommender.EmployeeId != request.EmployeeId)
                    return new ResultViewModel { StatusCode = 403, Description = "You are not the current recommender for this application." };
            }
            else
            {
                if (!entity.FinalApproverId.HasValue || entity.FinalApproverId.Value != request.EmployeeId)
                    return new ResultViewModel { StatusCode = 403, Description = "You are not the final approver for this application." };
            }

            // Audit row.
            entity.ReturnHistory.Add(new LeaveApplicationReturnHistory
            {
                LeaveApplicationId = entity.LeaveApplicationId,
                ReturnedByEmployeeId = request.EmployeeId,
                ReturnedDate = DateTimeOffset.UtcNow,
                Reason = request.Reason.Trim()
            });

            // Reset for resubmission. The submit handler will re-walk the chain on next submit;
            // here we additionally clear the parent's approve/decline columns and reset every
            // recommender row so previously approved steps don't carry over.
            entity.LeaveApplicationStatusId = 1; // Draft
            entity.ApprovedByEmployeeId = null;
            entity.ApprovedDate = null;
            entity.DeclinedByEmployeeId = null;
            entity.DeclinedDate = null;
            entity.Remark = null;
            entity.LastUpdatedBy = "Returner";
            entity.Lastupdate = DateTimeOffset.UtcNow;

            foreach (var r in entity.Recommenders)
            {
                r.Status = 1;
                r.RemarkText = null;
                r.ActionedDate = null;
            }

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                return new ResultViewModel { StatusCode = 500, Description = $"Return failed: {detail}" };
            }

            // Notify the applicant via persisted notification + real-time SignalR. We swallow any
            // failure so a notification glitch doesn't make the Return action itself fail.
            try
            {
                await _notifier.NotifyReturnedAsync(entity.LeaveApplicationId, entity.ApplicantEmployeeId, request.EmployeeId, request.Reason.Trim());
            }
            catch
            {
                // Intentionally swallowed.
            }

            return new ResultViewModel { StatusCode = 200, Description = "Application returned to applicant." };
        }
    }
}
