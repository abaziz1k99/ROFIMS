using Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.EmployeeInfo;
using rab.Models;
using ViewModels;

namespace Handler.EmployeeInfo;

/// <summary>
/// Decides whether the current user may VIEW (and therefore add) a given employee
/// on the note-sheet members table. Mirrors the two-axis scope of the serving /
/// ex-member lists EXACTLY:
///   - member-type allowlist (fail-closed when the user has zero rows configured), and
///   - org-tree descendant closure (empty = full org access / no restriction),
///     matched via the 7-level hierarchy OR-chain on vw_ServingMemberFilter.
/// </summary>
public class CheckMemberAccessHandler
    : IRequestHandler<CheckMemberAccess, MemberAccessResultDto>
{
    private readonly Entity _db;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;
    private readonly IIdentityUserRabUnitAccessQuery _rabAccessQuery;

    public CheckMemberAccessHandler(
        Entity db,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery,
        IIdentityUserRabUnitAccessQuery rabAccessQuery)
    {
        _db = db;
        _memberTypeAccessQuery = memberTypeAccessQuery;
        _rabAccessQuery = rabAccessQuery;
    }

    public async Task<MemberAccessResultDto> Handle(CheckMemberAccess request, CancellationToken cancellationToken)
    {
        // No auth context (legacy / internal callers) → unrestricted. Matches how
        // the serving handlers skip scoping when the user id is empty.
        if (string.IsNullOrWhiteSpace(request.CurrentUserId))
            return new MemberAccessResultDto { Accessible = true };

        var userId = request.CurrentUserId;

        // ── Member-type axis (fail-closed) ──
        // Empty allowlist = NO access (the user has no member-type rows configured).
        var allowedMemberTypeIds = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(userId);
        if (allowedMemberTypeIds.Count == 0)
            return new MemberAccessResultDto { Accessible = false, Reason = "No member-type access configured." };

        var employeeMemberType = await _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.EmployeeID == request.EmployeeId)
            .Select(e => e.MemberType)
            .FirstOrDefaultAsync(cancellationToken);

        if (employeeMemberType == null || !allowedMemberTypeIds.Contains(employeeMemberType.Value))
            return new MemberAccessResultDto { Accessible = false, Reason = "Employee's member type is outside your access." };

        // ── Org-tree axis ──
        // Descendant CLOSURE of the caller's selected nodes. Empty = full access,
        // so (member-type already passed) the employee is accessible.
        var closure = await _rabAccessQuery.GetAccessibleOrgNodeIdsAsync(userId);
        if (closure.Count == 0)
            return new MemberAccessResultDto { Accessible = true };

        // The employee is in scope when ANY of their assigned hierarchy levels
        // falls inside the closure — same 7-level OR-chain semantic as the lists.
        var inScope = await _db.VwServingMemberFilter
            .AsNoTracking()
            .Where(v => v.EmployeeID == request.EmployeeId)
            .AnyAsync(v =>
                   (v.OrganogramPlacementCodeId != null && closure.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId       != null && closure.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId          != null && closure.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId        != null && closure.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId           != null && closure.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId             != null && closure.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId                 != null && closure.Contains(v.RABUnitId.Value)),
                cancellationToken);

        if (!inScope)
            return new MemberAccessResultDto { Accessible = false, Reason = "Employee is outside your assigned organization scope." };

        return new MemberAccessResultDto { Accessible = true };
    }
}
