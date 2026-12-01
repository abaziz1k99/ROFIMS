using rab.Models;
using ViewModels;

namespace Interfaces;

public interface ILeaveApplicationFilteredPaginatedQuery
{
    Task<(List<LeaveApplication> Items, int TotalCount)> GetByStatusForUserPaginatedFilteredAsync(
        int? leaveApplicationStatusId,
        int currentUserEmployeeId,
        string typeFilter,
        LeaveApplicationFilterRequest filter,
        Pagination pagination,
        CancellationToken cancellationToken = default,
        int[] additionalStatusIds = null,
        string myDecisionFilter = null,
        bool includeReturned = false,
        bool onlyReturned = false);
}
