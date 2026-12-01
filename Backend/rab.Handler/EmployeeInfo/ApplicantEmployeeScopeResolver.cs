using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Handler.EmployeeInfo;

/// <summary>
/// Resolves the two-axis applicant-employee access scope (member-type allowlist +
/// org-tree descendant closure) for a given identity user, reusing the SAME
/// mechanism as the serving / ex-member lists and CheckMemberAccessHandler:
///   - <see cref="IIdentityUserMemberTypeAccessQuery"/> for the member-type allowlist
///     (empty = FAIL-CLOSED / no access), and
///   - <see cref="IIdentityUserRabUnitAccessQuery"/> for the org-node closure
///     (empty = FULL org access / no restriction), resolved to a concrete set of
///     EmployeeIDs via the 7-level hierarchy OR-chain on vw_ServingMemberFilter.
/// </summary>
public sealed class ApplicantEmployeeScope
{
    /// <summary>The member-type CodeIds the user may see.</summary>
    public List<int> AllowedMemberTypeIds { get; init; } = new();

    /// <summary>
    /// null = unrestricted org access (the closure was empty); otherwise the set of
    /// EmployeeIDs whose hierarchy placement falls inside the user's org closure.
    /// </summary>
    public HashSet<int> AllowedEmployeeIds { get; init; }

    /// <summary>
    /// True when the user has zero member-type rows configured → fail-closed:
    /// callers should return an empty result.
    /// </summary>
    public bool NoAccess { get; init; }
}

public static class ApplicantEmployeeScopeResolver
{
    /// <summary>
    /// Builds the applicant-employee access scope for <paramref name="userId"/>.
    /// Callers must only invoke this when the user id is non-empty (an empty id
    /// means "unrestricted", matching the other list handlers).
    /// </summary>
    public static async Task<ApplicantEmployeeScope> ResolveAsync(
        Entity db,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery,
        string userId,
        CancellationToken cancellationToken = default)
    {
        // ── Member-type axis (fail-closed) ──
        // Empty allowlist = NO access (the user has no member-type rows configured).
        var allowedMemberTypeIds = await memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(userId);
        if (allowedMemberTypeIds == null || allowedMemberTypeIds.Count == 0)
            return new ApplicantEmployeeScope { NoAccess = true };

        // ── Org-tree axis ──
        // Descendant CLOSURE of the caller's selected nodes. Empty = full access
        // (no org restriction) → AllowedEmployeeIds stays null.
        var closure = await rabAccessQuery.GetAccessibleOrgNodeIdsAsync(userId);
        HashSet<int> allowedEmployeeIds = null;
        if (closure is { Count: > 0 })
        {
            var allowedList = closure.Distinct().ToList();

            // Resolve the org closure to a concrete set of EmployeeIDs: an employee
            // is in scope when ANY of their assigned hierarchy levels falls inside
            // the closure — the exact 7-level OR-chain copied from
            // EmployeeServiceOverviewQuery (lines 40-56) / CheckMemberAccessHandler.
            var matching = await db.VwServingMemberFilter
                .AsNoTracking()
                .Where(v =>
                       (v.OrganogramPlacementCodeId != null && allowedList.Contains(v.OrganogramPlacementCodeId.Value))
                    || (v.RABSubSectionCodeId       != null && allowedList.Contains(v.RABSubSectionCodeId.Value))
                    || (v.RABSectionCodeId          != null && allowedList.Contains(v.RABSectionCodeId.Value))
                    || (v.RABSubBranchCodeId        != null && allowedList.Contains(v.RABSubBranchCodeId.Value))
                    || (v.RABBranchCodeId           != null && allowedList.Contains(v.RABBranchCodeId.Value))
                    || (v.RABWingCodeId             != null && allowedList.Contains(v.RABWingCodeId.Value))
                    || (v.RABUnitId                 != null && allowedList.Contains(v.RABUnitId.Value)))
                .Select(v => v.EmployeeID)
                .ToListAsync(cancellationToken);

            allowedEmployeeIds = new HashSet<int>(matching);
        }

        return new ApplicantEmployeeScope
        {
            AllowedMemberTypeIds = allowedMemberTypeIds,
            AllowedEmployeeIds = allowedEmployeeIds
        };
    }
}
