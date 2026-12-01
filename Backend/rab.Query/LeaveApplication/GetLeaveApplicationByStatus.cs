using MediatR;

namespace Queries.LeaveApplication
{
    /// <summary>Get leave applications by workflow status. 1=Draft, 2=PendingApproval, 3=Approved, 4=Declined. Null = all.</summary>
    public record GetLeaveApplicationByStatus(int? LeaveApplicationStatusId) : IRequest<IQueryable<rab.Models.LeaveApplication>>;
}
