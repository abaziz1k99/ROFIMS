using MediatR;
using ViewModels;

namespace Queries.LeaveApplication
{
    /// <summary>
    /// Admin-style "full history" query: returns every leave application matching the optional filter,
    /// without user-visibility narrowing. Each item carries its full Recommenders chain so the UI can
    /// render Prepared-by / Recommenders / Approver / Present Status columns.
    /// </summary>
    /// <param name="StatusIds">Optional list of LeaveApplicationStatusIds to include (empty = all statuses).</param>
    /// <param name="Filter">Optional filter (RabId, ServiceId, LeaveTypeId, FromDate, ToDate).</param>
    /// <param name="Pagination">page_no, row_per_page.</param>
    public record GetAllLeaveApplicationPaginated(
        int[] StatusIds,
        LeaveApplicationFilterRequest Filter,
        Pagination Pagination) : IRequest<(List<rab.Models.LeaveApplication> Items, int TotalCount)>
    {
        /// <summary>JWT-derived identity user id; controller sets this. When set,
        /// the handler restricts results to applicants inside the caller's org-tree
        /// closure + allowed member-type set. Null leaves results unfiltered.</summary>
        public string? CurrentUserId { get; init; }
    }
}
