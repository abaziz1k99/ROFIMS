using MediatR;

namespace Queries.LeaveApplication
{
    /// <summary>Get leave applications by status, filtered to those visible to the given user (applicant, appliedBy, or finalApprover).</summary>
    public record GetLeaveApplicationByStatusForUser(int? LeaveApplicationStatusId, int CurrentUserEmployeeId) : IRequest<IQueryable<rab.Models.LeaveApplication>>;
}
