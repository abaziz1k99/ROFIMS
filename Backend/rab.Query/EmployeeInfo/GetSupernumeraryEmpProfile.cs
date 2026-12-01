using MediatR;
using ViewModels;

namespace Queries.EmployeeInfo;

/// <summary>
/// Fetches a supernumerary employee's profile by EmployeeID.
///
/// <para>
/// Access policy: ONLY the caller's member-type allowlist is enforced. Org-tree
/// scope is intentionally NOT checked because supernumerary employees haven't
/// been placed on the org tree yet (no Unit / Wing / Branch / … assigned), so
/// the org-scope filter would always reject them and starve the
/// <c>/supernumerary-list</c> / <c>/supernumerary-profile/{id}</c> pages.
/// Returns null when the row doesn't exist OR when the caller is denied —
/// controller surfaces both as 404 (avoids leaking existence of out-of-scope ids).
/// </para>
/// </summary>
public record GetSupernumeraryEmpProfile(int EmployeeID, string? CurrentUserId = null) : IRequest<SupernumeraryEmpProfile?>;
