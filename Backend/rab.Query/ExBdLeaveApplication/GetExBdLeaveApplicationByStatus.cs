using MediatR;

namespace Queries.ExBdLeaveApplication
{
    /// <summary>
    /// Get Ex-BD leave applications by status.
    /// Values: Received | Processing | Approved | Cleared | null (all)
    /// </summary>
    public record GetExBdLeaveApplicationByStatus(string ApplicationStatus) : IRequest<IQueryable<rab.Models.ExBdLeaveApplication>>;
}
