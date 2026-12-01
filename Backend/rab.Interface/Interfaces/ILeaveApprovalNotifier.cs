using System;
using System.Threading.Tasks;

namespace Interfaces
{
    /// <summary>Sends real-time notifications about leave-application workflow events.</summary>
    public interface ILeaveApprovalNotifier
    {
        /// <summary>Notifies the final approver (by employee ID) about a pending leave application. No-op if approver has no mapped user.</summary>
        Task NotifyApproverAsync(int leaveApplicationId, int applicantEmployeeId, int? finalApproverEmployeeId, DateOnly fromDate, DateOnly toDate, int leaveTypeId);

        /// <summary>Notifies the applicant that their leave application was returned for corrections.</summary>
        Task NotifyReturnedAsync(int leaveApplicationId, int applicantEmployeeId, int returnedByEmployeeId, string reason);
    }
}
