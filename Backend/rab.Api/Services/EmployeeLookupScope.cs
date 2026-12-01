using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace rab.Api.Services;

/// <summary>One data boundary for employee search and direct-ID entry-page lookups.</summary>
public sealed class EmployeeLookupScope(Entity db, IIdentityUserMemberTypeAccessQuery memberTypes, IIdentityUserRabUnitAccessQuery units)
{
    public async Task<IQueryable<EmployeeInfo>> ApplyAsync(IQueryable<EmployeeInfo> employees, string userId)
    {
        // These are authenticated HTTP lookups. Missing identity is never an unrestricted caller.
        if (string.IsNullOrWhiteSpace(userId)) return employees.Where(e => false);
        var types = await memberTypes.GetMemberTypeIdsByUserIdAsync(userId);
        if (types == null || types.Count == 0) return employees.Where(e => false);
        employees = employees.Where(e => e.MemberType.HasValue && types.Contains(e.MemberType.Value));
        var closure = await units.GetAccessibleOrgNodeIdsAsync(userId);
        if (closure == null) throw new InvalidOperationException("Unable to resolve employee unit access.");
        if (closure.Count == 0) return employees; // All units; organization EF filters still apply.
        return employees.Where(e => db.VwEmployeeServiceOverview.Any(v => v.EmployeeID == e.EmployeeID
            && v.PostingStatus == PostingStatus.Servings
            && ((v.OrganogramPlacementCodeId.HasValue && closure.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId.HasValue && closure.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId.HasValue && closure.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId.HasValue && closure.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId.HasValue && closure.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId.HasValue && closure.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId.HasValue && closure.Contains(v.RABUnitId.Value)))));
    }

    public async Task<bool> CanReadAsync(int employeeId) => await (await ApplyAsync(db.EmployeeInfo.AsNoTracking(), db.OrganizationScope.UserId))
        .AnyAsync(e => e.EmployeeID == employeeId);
}
