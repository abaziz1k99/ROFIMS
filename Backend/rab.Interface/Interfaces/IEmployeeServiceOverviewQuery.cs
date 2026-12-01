using rab.Models;
using ViewModels;

namespace Interfaces;

public interface IEmployeeServiceOverviewQuery
{
    /// <summary>
    /// Gets basic service information of serving members.
    /// Conditions: PostingStatus = Servings, Status = true, RABID not null, DateOfCommission not null.
    /// </summary>
    Task<List<EmployeeServiceOverview>> GetServingMembersAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets basic service information of serving members with server-side pagination.
    /// Conditions: PostingStatus = Servings, Status = true, RABID not null, DateOfCommission not null.
    /// <paramref name="allowedMemberTypeIds"/>: non-null restricts results to those MemberTypeIds; null = no access-scope filter.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts results to those RABUnitIds; null = no RAB-Unit-scope filter (user has access to all units).
    /// </summary>
    Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetServingMembersPaginatedAsync(int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, List<int>? allowedRabUnitIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Total count of presently-serving members (PostingStatus = Servings).
    /// <paramref name="allowedMemberTypeIds"/>: non-null restricts results to those MemberTypeIds; null = no access-scope filter.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts results to those org nodes; null = no RAB-Unit-scope filter.
    /// </summary>
    Task<int> GetServingMembersCountAsync(List<int>? allowedMemberTypeIds, List<int>? allowedRabUnitIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets serving members with filters (ID, name, RAB unit, rank, corps/trade, RAB duration, permanent district, wife permanent district, appointment) and pagination.
    /// <paramref name="allowedMemberTypeIds"/>: non-null restricts results to those MemberTypeIds; null = no access-scope filter.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts results to those RABUnitIds; null = no RAB-Unit-scope filter (user has access to all units).
    /// </summary>
    Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetServingMembersPaginatedWithFilterAsync(ServingMemberFilterRequest filter, int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, List<int>? allowedRabUnitIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Serving member counts rolled up to each org CommonCode node (walk up from placement to root).
    /// </summary>
    Task<List<OrganogramCountItem>> GetServingOrganogramCountsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the minimum hierarchy + member-type fields needed to access-check
    /// a single employee profile request. Returns null when no employee row
    /// exists for the given id. Used by handlers that fetch a single profile
    /// by direct id (e.g. <c>GetEmployeePersonalServiceOverview</c>) to gate
    /// access against the caller's accessible-org-node closure and member-type
    /// allowlist before returning the full row.
    /// </summary>
    Task<EmployeeAccessPlacementDto?> GetEmployeeAccessPlacementAsync(int employeeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// From a set of candidate <paramref name="employeeIds"/>, returns only those
    /// that are (a) presently serving AND (b) have at least one hierarchy level
    /// (Unit / Wing / Branch / Sub-Branch / Section / Sub-Section /
    /// OrganogramPlacement) in <paramref name="allowedOrgNodeIds"/>.
    ///
    /// Used by the global "Search by RAB ID / Service ID" gate to keep scoped
    /// users from finding ex-members or anyone outside their org-tree closure.
    /// Empty input lists return empty output (no DB call).
    /// </summary>
    Task<HashSet<int>> GetAccessibleEmployeeIdsAsync(
        IReadOnlyCollection<int> employeeIds,
        IReadOnlyCollection<int> allowedOrgNodeIds,
        CancellationToken cancellationToken = default);
}
