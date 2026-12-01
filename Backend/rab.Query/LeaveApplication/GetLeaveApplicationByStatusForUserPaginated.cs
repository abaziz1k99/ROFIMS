using MediatR;
using ViewModels;

namespace Queries.LeaveApplication
{
    /// <summary>Get leave applications by status, filtered for user visibility and type, with pagination. Optional filter for RAB ID, Service ID, Leave Type, Date range.</summary>
    /// <param name="LeaveApplicationStatusId">2=Pending, 3=Approved, 4=Declined.</param>
    /// <param name="CurrentUserEmployeeId">Current user's employee ID.</param>
    /// <param name="TypeFilter">myApplication, applyForOther, actionTakenByMe, actionRequiredByMe.</param>
    /// <param name="Filter">Optional filter (RabId, ServiceId, LeaveTypeId, FromDate, ToDate).</param>
    /// <param name="Pagination">page_no, row_per_page.</param>
    /// <param name="AdditionalStatusIds">Optional extra status IDs combined with LeaveApplicationStatusId (e.g. for an "All Approved & Declined" filter pass {3,4}).</param>
    /// <param name="MyDecisionFilter">Used with TypeFilter='actionTakenByMe' to narrow by the current user's own decision: 'approved' | 'declined' | null.</param>
    /// <param name="IncludeReturned">When true, also include applications that are currently in Draft (status=1) AND have at least one return-history row.</param>
    /// <param name="OnlyReturned">When true, ignore the status filter and return ONLY currently-returned apps (status=1 AND has return history).</param>
    public record GetLeaveApplicationByStatusForUserPaginated(
        int? LeaveApplicationStatusId,
        int CurrentUserEmployeeId,
        string TypeFilter,
        LeaveApplicationFilterRequest Filter,
        Pagination Pagination,
        int[] AdditionalStatusIds = null,
        string MyDecisionFilter = null,
        bool IncludeReturned = false,
        bool OnlyReturned = false) : IRequest<(List<rab.Models.LeaveApplication> Items, int TotalCount)>;
}
