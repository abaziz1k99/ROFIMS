using Data;
using Identity.Models;
using Identity.Services;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace rab.Api.Services;

public sealed record OrganizationOption(int OrgId, string OrgNameEN, string OrgNameBN, bool IsActive);
public sealed record UserOrganizationScope(string UserId, string OrganizationMode, List<int> OrganizationIds, List<OrganizationOption> Organizations);

public sealed class OrganizationScopeService(ApplicationDbContext identity, UserIpConnections connections)
{
    public async Task LoadAsync(string userId, OrganizationDataScope scope, CancellationToken ct = default)
    {
        var grants = await identity.OrganizationAccesses.AsNoTracking()
            .Where(a => a.IdentityUserId == userId)
            .Select(a => new { a.OrganizationId, a.Organization.Status, a.Organization.ParentOrg }).ToListAsync(ct);
        scope.UserId = userId;
        scope.IsRestricted = grants.Count > 0;
        scope.OrganizationIds = grants.Where(a => a.Status == true && a.ParentOrg == null).Select(a => a.OrganizationId).ToArray();
    }

    public async Task<UserOrganizationScope> GetAsync(string userId, CancellationToken ct = default)
    {
        var grants = await identity.OrganizationAccesses.AsNoTracking().Where(a => a.IdentityUserId == userId)
            .OrderBy(a => a.Organization.SortOrder).ThenBy(a => a.Organization.OrgNameEN)
            .Select(a => new OrganizationOption(a.OrganizationId, a.Organization.OrgNameEN, a.Organization.OrgNameBN, a.Organization.Status == true))
            .ToListAsync(ct);
        return new(userId, grants.Count == 0 ? "all" : "specific", grants.Select(g => g.OrgId).ToList(), grants);
    }

    public async Task<string> ValidateAsync(string mode, List<int> ids, string targetUserId, string callerUserId, CancellationToken ct = default)
    {
        if (mode is not ("all" or "specific") || ids == null || ids.Any(id => id <= 0)
            || (mode == "all" && ids.Count != 0) || (mode == "specific" && ids.Count == 0))
            return "Select All organizations, or select at least one valid organization in Specific mode.";
        var distinct = ids.Distinct().ToList();
        var existing = string.IsNullOrEmpty(targetUserId) ? [] : await identity.OrganizationAccesses.AsNoTracking()
            .Where(a => a.IdentityUserId == targetUserId).Select(a => a.OrganizationId).ToListAsync(ct);
        var eligible = await identity.MotherOrganizations.AsNoTracking()
            .Where(o => distinct.Contains(o.OrgId) && o.ParentOrg == null && (o.Status == true || existing.Contains(o.OrgId)))
            .Select(o => o.OrgId).ToListAsync(ct);
        if (eligible.Count != distinct.Count) return "One or more organizations are invalid, inactive, or are not mother organizations.";

        // Data delegation is separate from role-based account-management permission.
        if (!string.IsNullOrEmpty(callerUserId))
        {
            var callerGrants = await identity.OrganizationAccesses.AsNoTracking().Where(a => a.IdentityUserId == callerUserId)
                .Select(a => a.OrganizationId).ToListAsync(ct);
            if (callerGrants.Count > 0 && (mode == "all" || distinct.Except(callerGrants).Any()))
                return "You cannot grant organization access outside your own scope.";
        }
        return null;
    }

    /// <summary>Stage changes on the Identity context; UserManager's save commits user + grants atomically.</summary>
    public async Task StageAsync(ApplicationUser user, string mode, List<int> ids, string actor, CancellationToken ct = default)
    {
        var existing = await identity.OrganizationAccesses.Where(a => a.IdentityUserId == user.Id).ToListAsync(ct);
        var incoming = mode == "all" ? new HashSet<int>() : ids.ToHashSet();
        identity.OrganizationAccesses.RemoveRange(existing.Where(a => !incoming.Contains(a.OrganizationId)));
        var retained = existing.Select(a => a.OrganizationId).ToHashSet();
        foreach (var id in incoming.Except(retained)) user.OrganizationAccesses.Add(NewGrant(user.Id, id, actor));
    }

    public static IdentityUserOrganizationAccess NewGrant(string userId, int id, string actor) => new()
    {
        IdentityUserId = userId, OrganizationId = id, InsertBy = actor, UpdateBy = actor,
        DateAdded = DateTimeOffset.UtcNow, DateUpdate = DateTimeOffset.UtcNow
    };

    public void ScopeChanged(string userId) => connections.DisconnectUser(userId);
}
