using rab.Models;

namespace Interfaces;

public interface ISupernumeraryListQuery
{
    Task<List<EmployeeList>> GetByOrgIdsAndMemberTypeAsync(
        List<int> orgIds,
        int memberTypeId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Same filters as paginated, returns full list for client-side pagination.
    /// <paramref name="memberTypeIds"/> is the user's Member Type selection (a multiselect on the
    /// Supernumerary List / New Joinee screens); null or empty = no member-type filter. It is the
    /// user's own filter and is distinct from <paramref name="allowedMemberTypeIds"/>, which is the
    /// permission scope applied on top of it.
    /// <paramref name="allowedMemberTypeIds"/> restricts results to those member types when non-null
    /// (null = no access-scope filter; empty list = no access and caller should short-circuit before invoking).
    /// <paramref name="allowedEmployeeIds"/> is the precomputed org-scope closure of EmployeeIDs the caller
    /// may see; non-null restricts the result to those employees (vw_EmployeeList carries no hierarchy code
    /// columns, so org-scope is resolved upstream against vw_ServingMemberFilter). Null = no org-scope filter
    /// (full org access).
    /// </summary>
    Task<List<EmployeeList>> GetByFiltersAsync(
        List<int>? orgIds,
        List<int>? memberTypeIds,
        int? rankId,
        int? tradeId,
        DateOnly? joiningDateFrom,
        DateOnly? joiningDateTo,
        DateOnly? joiningDateInRABFrom,
        DateOnly? joiningDateInRABTo,
        DateOnly? createdDateFrom,
        DateOnly? createdDateTo,
        List<int>? allowedMemberTypeIds,
        IReadOnlyCollection<int>? allowedEmployeeIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Resolves the set of EmployeeIDs that fall within the given org-node descendant
    /// closure by intersecting the 7 hierarchy levels on vw_ServingMemberFilter (the same
    /// OR-chain the serving-members list uses). Used to org-scope vw_EmployeeList queries,
    /// which lack hierarchy code columns. An empty <paramref name="allowedRabUnitIds"/>
    /// returns null (= unrestricted / full org access); otherwise a (possibly empty) set.
    /// </summary>
    Task<HashSet<int>?> GetEmployeeIdsByOrgScopeAsync(
        List<int>? allowedRabUnitIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// <paramref name="allowedMemberTypeIds"/> restricts results to those member types when non-null
    /// (null = no member-type access-scope filter; empty list = no access and the caller should
    /// short-circuit before invoking). <paramref name="allowedRabUnitIds"/> is the descendant closure
    /// of the user's selected org-nodes; non-null/non-empty restricts the result to records whose
    /// hierarchy intersects the closure (org-scope), null/empty = full org access.
    /// </summary>
    Task<(List<EmployeeList> Items, int TotalCount)> GetByOrgIdsAndMemberTypePaginatedAsync(
        List<int>? orgIds,
        int? memberTypeId,
        int? rankId,
        int? tradeId,
        DateOnly? joiningDateFrom,
        DateOnly? joiningDateTo,
        DateOnly? joiningDateInRABFrom,
        DateOnly? joiningDateInRABTo,
        int pageNo,
        int rowPerPage,
        List<int>? allowedMemberTypeIds,
        List<int>? allowedRabUnitIds,
        string? serviceId = null,
        string? rabId = null,
        string? nameEnglish = null,
        int? corpsId = null,
        int? permanentDistrictType = null,
        int? wifePermanentDistrictType = null,
        CancellationToken cancellationToken = default);

    Task<(List<EmployeeList> Items, int TotalCount)> GetByPostingStatusPaginatedAsync(
        string postingStatus,
        int pageNo,
        int rowPerPage,
        List<int>? orgIds = null,
        int? memberTypeId = null,
        int? rankId = null,
        int? tradeId = null,
        string? serviceId = null,
        string? rabId = null,
        string? nameEnglish = null,
        int? corpsId = null,
        int? permanentDistrictType = null,
        int? wifePermanentDistrictType = null,
        CancellationToken cancellationToken = default);

    /// <summary>Returns employees where IsSendingNotesheetStatus equals the given status (e.g. draft).</summary>
    Task<List<EmployeeList>> GetByIsSendingNotesheetStatusAsync(string status, CancellationToken cancellationToken = default);

    /// <summary>Returns serving employees (PostingStatus=Servings) where IsSendingNotesheetStatus is null/empty (not in any posting process).</summary>
    Task<List<EmployeeList>> GetServingEmployeesAvailableForPostingAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns employees marked for inter posting (IsSendingNotesheetStatus = draftInterPosting) that are NOT yet in DraftInterPostingDetail.</summary>
    Task<List<EmployeeList>> GetEmployeesMarkedForInterPostingAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns employees by PostingStatus (e.g. PendingForJoining).</summary>
    Task<List<EmployeeList>> GetByPostingStatusAsync(
        string postingStatus,
        List<int>? orgIds = null,
        int? memberTypeId = null,
        int? rankId = null,
        int? tradeId = null,
        CancellationToken cancellationToken = default);
}
