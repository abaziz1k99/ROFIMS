using rab.Models;
using ViewModels;

namespace Interfaces;

public interface IExMemberServiceOverviewQuery
{
    /// <summary>
    /// Gets basic service information of ex-members (PostingStatus = ExMember).
    /// RAB Unit from Top 1 PreviousRABServiceInfo ORDER BY ServiceFrom DESC.
    /// </summary>
    Task<List<EmployeeServiceOverview>> GetExMembersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets ex-members with server-side pagination.
    /// <paramref name="allowedMemberTypeIds"/>: non-null restricts results to those MemberTypeIds; null = no access-scope filter.
    /// </summary>
    Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetExMembersPaginatedAsync(int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets ex-members with filters and pagination.
    /// <paramref name="allowedMemberTypeIds"/>: non-null restricts results to those MemberTypeIds; null = no access-scope filter.
    /// </summary>
    Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetExMembersPaginatedWithFilterAsync(ServingMemberFilterRequest filter, int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, CancellationToken cancellationToken = default);
}
