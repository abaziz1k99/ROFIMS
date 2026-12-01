using MediatR;
using ViewModels;

namespace Commands.LeaveApplication
{
    /// <summary>
    /// Sends a Pending leave application back to the applicant for corrections.
    /// Issued by the current pending recommender or the final approver.
    /// </summary>
    public record ReturnLeaveApplication(int LeaveApplicationId, int EmployeeId, string Reason) : IRequest<ResultViewModel>;
}
