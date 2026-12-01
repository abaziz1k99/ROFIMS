using MediatR;

namespace Queries.LeaveApplication
{
    /// <summary>Get leave applications by applicant employee ID (for "my applications" list).</summary>
    public record GetLeaveApplicationByApplicant(int ApplicantEmployeeId) : IRequest<IQueryable<rab.Models.LeaveApplication>>;
}
