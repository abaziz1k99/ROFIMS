using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using rab.Models;
using ViewModels;

namespace Interfaces;

public interface IDynamicSearchQuery
{
    /// <summary>
    /// Employee dynamic search with access-scope enforcement.
    /// Member-type allowlist filters the dataset. Org-tree allowlist
    /// filters the dataset AND forces "Servings" (the org tree only
    /// covers serving members). Returns <c>OrgScopeRestricted = true</c>
    /// when the caller has an org-tree allowlist so the FE can lock its
    /// Member Status dropdown to "Servings".
    /// </summary>
    Task<(List<DynamicSearchEmployeeView> Items, int TotalCount, bool OrgScopeRestricted)> SearchEmployeesAsync(
        DynamicSearchRequest request, string currentUserId, CancellationToken cancellationToken = default);

    Task<(List<DynamicSearchOfficeView> Items, int TotalCount)> SearchOfficeAsync(
        DynamicSearchRequest request, CancellationToken cancellationToken = default);
}
