using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Repositories;

public class MemberTypeWiseManpowerQuery : IMemberTypeWiseManpowerQuery
{
    private readonly Entity _db;

    public MemberTypeWiseManpowerQuery(Entity db)
    {
        _db = db;
    }

    public Task<MemberTypeWiseManpowerResponse> GetMemberTypeWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default)
        => GetCoreAsync(allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, useEquivalentNameAuth: false, ct);

    public Task<MemberTypeWiseManpowerResponse> GetMemberTypeWiseManpowerByEquivalentNameAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default)
        => GetCoreAsync(allowedRabUnitIds, allowedMemberTypeIds, filterRabCodeId, useEquivalentNameAuth: true, ct);

    private async Task<MemberTypeWiseManpowerResponse> GetCoreAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId,
        bool useEquivalentNameAuth,
        CancellationToken ct = default)
    {
        if (allowedMemberTypeIds is { Count: 0 }) allowedMemberTypeIds = null;
        if (allowedRabUnitIds    is { Count: 0 }) allowedRabUnitIds    = null;

        // 1. Active mother organisations (ParentOrg == null mirrors GetAllActiveMotherOrgs)
        var orgs = await _db.MotherOrg
            .AsNoTracking()
            .Where(o => o.ParentOrg == null && o.Status == true)
            .OrderBy(o => o.SortOrder ?? int.MaxValue)
            .ThenBy(o => o.OrgId)
            .ToListAsync(ct);

        // 2. Member types — CommonCode WHERE CodeType = "EmployeeType".
        //    basic-setup/mother-org-rank.parentCodeId points at one of these rows.
        var memberTypes = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "EmployeeType" && c.Status == true)
            .OrderBy(c => c.SortOrder ?? int.MaxValue)
            .ThenBy(c => c.CodeId)
            .ToListAsync(ct);

        // If the caller's member-type allowlist covers EVERY active EmployeeType,
        // treat it as unrestricted — admin checked every box; skip filter and
        // omit the scope chip from the UI title.
        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count >= memberTypes.Count)
            allowedMemberTypeIds = null;

        // Restrict the visible member-type rows to the user's allowlist. The
        // member types here are both the row labels AND the filter axis, so we
        // intersect after the count-check above.
        if (allowedMemberTypeIds != null)
            memberTypes = memberTypes.Where(mt => allowedMemberTypeIds.Contains(mt.CodeId)).ToList();

        // 3. Ranks (CodeType = "MotherOrgRank"). Used both to map rank → member type via
        //    ParentCodeId (for vacancy-distribution Auth roll-up) and to determine which
        //    member types are *configured* for each org (so empty orgs still appear).
        var allRanks = await _db.CommonCode
            .AsNoTracking()
            .Where(c => c.CodeType == "MotherOrgRank" && c.Status == true)
            .ToListAsync(ct);

        // rankId -> memberTypeId (rank.ParentCodeId)
        var memberTypeByRankId = allRanks
            .Where(r => r.ParentCodeId != null)
            .ToDictionary(r => r.CodeId, r => r.ParentCodeId!.Value);

        // orgId -> set of member-type IDs configured via basic-setup/mother-org-rank
        var configuredMemberTypesByOrg = allRanks
            .Where(r => r.ParentCodeId != null)
            .GroupBy(r => r.OrgId)
            .ToDictionary(g => g.Key, g => g.Select(r => r.ParentCodeId!.Value).Distinct().ToHashSet());

        // 4. Resolve user-restricted scope (Auth + Held + display).
        //    Auth: vacancy distribution rows whose RABCodeId is inside the unit subtree.
        //    Held: employees whose currently-active PreviousRABServiceInfo points at one of those units.
        List<int>? allowedRabCodeIds = null;
        List<int>? allowedEmployeeIds = null;
        List<string>? accessibleUnitNamesEN = null;
        List<string>? accessibleUnitNamesBN = null;
        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            allowedRabCodeIds = await ExpandToDescendantCodeIdsAsync(allowedRabUnitIds, ct);

            var unitMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => allowedRabUnitIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);
            accessibleUnitNamesEN = unitMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            accessibleUnitNamesBN = unitMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        // User-chosen org-tree node filter: expand to its descendant closure and
        // intersect with the access closure (filter can never widen beyond access).
        if (filterRabCodeId is int fid && fid > 0)
        {
            var filterClosure = await ExpandToDescendantCodeIdsAsync(new List<int> { fid }, ct);
            allowedRabCodeIds = allowedRabCodeIds == null
                ? filterClosure
                : allowedRabCodeIds.Intersect(filterClosure).ToList();
        }

        // Resolve the held-employee set from the FINAL RAB closure (access ∩ filter).
        if (allowedRabCodeIds != null)
        {
            allowedEmployeeIds = allowedRabCodeIds.Count == 0
                ? new List<int>()
                : await _db.PreviousRABServiceInfo
                    .AsNoTracking()
                    .Where(p => p.IsCurrentlyActive
                                && (
                                       (p.RABSubSectionCodeId != null && allowedRabCodeIds.Contains(p.RABSubSectionCodeId.Value))
                                    || (p.RABSectionCodeId    != null && allowedRabCodeIds.Contains(p.RABSectionCodeId.Value))
                                    || (p.RABSubBranchCodeId  != null && allowedRabCodeIds.Contains(p.RABSubBranchCodeId.Value))
                                    || (p.RABBranchCodeId     != null && allowedRabCodeIds.Contains(p.RABBranchCodeId.Value))
                                    || (p.RABWingCodeId       != null && allowedRabCodeIds.Contains(p.RABWingCodeId.Value))
                                    || (p.RABUnitCodeId       != null && allowedRabCodeIds.Contains(p.RABUnitCodeId.Value))
                                   ))
                    .Select(p => p.EmployeeID)
                    .Distinct()
                    .ToListAsync(ct);
        }

        // 4b. Member-type display names for the scope chip + the rank-id allowlist
        // that maps the member-type access set onto the vacancy distribution axis.
        List<int>? allowedMotherOrgRankIds = null;
        List<string>? accessibleMemberTypeNamesEN = null;
        List<string>? accessibleMemberTypeNamesBN = null;
        if (allowedMemberTypeIds != null)
        {
            allowedMotherOrgRankIds = allRanks
                .Where(r => r.ParentCodeId != null && allowedMemberTypeIds.Contains(r.ParentCodeId.Value))
                .Select(r => r.CodeId)
                .ToList();

            var mtMeta = await _db.CommonCode
                .AsNoTracking()
                .Where(c => allowedMemberTypeIds.Contains(c.CodeId))
                .OrderBy(c => c.SortOrder ?? int.MaxValue)
                .ThenBy(c => c.CodeValueEN)
                .Select(c => new { c.CodeValueEN, c.CodeValueBN })
                .ToListAsync(ct);
            accessibleMemberTypeNamesEN = mtMeta.Select(x => x.CodeValueEN ?? string.Empty).ToList();
            accessibleMemberTypeNamesBN = mtMeta.Select(x => x.CodeValueBN ?? string.Empty).ToList();
        }

        // 5. Auth, rolled up to (OrgId, MemberTypeId).
        //
        //    Default: SUM MotherOrgRankVacancyDistribution.Quantity per (OrgId, RankId),
        //    mapped to member type via memberTypeByRankId (rank.ParentCodeId).
        //
        //    useEquivalentNameAuth=true: SUM EquivalentNameVacancyDistribution.Quantity per
        //    (OrgId, EquivalentNameId), mapped to member type via
        //    EquivalentName → RankEquivalent → MotherOrgRank.ParentCodeId. EquivalentName carries
        //    no member-type link of its own, so the rank-id allowlist isn't applied to Auth here —
        //    rows are already limited to the allowed member types, and RAB-unit/node scope still applies.
        var authDict = new Dictionary<(int OrgId, int MemberTypeId), int>();
        if (useEquivalentNameAuth)
        {
            // equivalentNameId → memberTypeId (via its mapped MotherOrgRank's ParentCodeId).
            var rankEquivalents = await _db.RankEquivalent.AsNoTracking().ToListAsync(ct);
            var memberTypeByEquivalentId = new Dictionary<int, int>();
            foreach (var re in rankEquivalents)
            {
                if (memberTypeByEquivalentId.ContainsKey(re.EquivalentNameID)) continue;
                if (memberTypeByRankId.TryGetValue(re.MotherOrgRankId, out var mtId))
                    memberTypeByEquivalentId[re.EquivalentNameID] = mtId;
            }

            var eqvAuthQuery = _db.EquivalentNameVacancyDistribution.AsNoTracking();
            if (allowedRabCodeIds != null)
                eqvAuthQuery = allowedRabCodeIds.Count == 0
                    ? eqvAuthQuery.Where(_ => false)
                    : eqvAuthQuery.Where(v => allowedRabCodeIds.Contains(v.RABCodeId));

            var authByOrgEqv = await eqvAuthQuery
                .GroupBy(v => new { v.OrgId, v.EquivalentNameId })
                .Select(g => new { g.Key.OrgId, EqvId = g.Key.EquivalentNameId, Auth = g.Sum(v => v.Quantity) })
                .ToListAsync(ct);

            foreach (var r in authByOrgEqv)
            {
                if (!memberTypeByEquivalentId.TryGetValue(r.EqvId, out var mtId)) continue;
                var key = (r.OrgId, mtId);
                authDict[key] = authDict.GetValueOrDefault(key) + r.Auth;
            }
        }
        else
        {
            var authQuery = _db.MotherOrgRankVacancyDistribution.AsNoTracking();
            if (allowedRabCodeIds != null)
                authQuery = allowedRabCodeIds.Count == 0
                    ? authQuery.Where(_ => false)
                    : authQuery.Where(v => allowedRabCodeIds.Contains(v.RABCodeId));
            if (allowedMotherOrgRankIds != null)
                authQuery = allowedMotherOrgRankIds.Count == 0
                    ? authQuery.Where(_ => false)
                    : authQuery.Where(v => allowedMotherOrgRankIds.Contains(v.MotherOrgRankId));

            var authByOrgRank = await authQuery
                .GroupBy(v => new { v.OrgId, v.MotherOrgRankId })
                .Select(g => new { g.Key.OrgId, RankId = g.Key.MotherOrgRankId, Auth = g.Sum(v => v.Quantity) })
                .ToListAsync(ct);

            foreach (var r in authByOrgRank)
            {
                if (!memberTypeByRankId.TryGetValue(r.RankId, out var mtId)) continue;
                var key = (r.OrgId, mtId);
                authDict[key] = authDict.GetValueOrDefault(key) + r.Auth;
            }
        }

        // 6. Held: COUNT EmployeeInfo grouped by (OrgId, MemberType), only currently serving.
        var heldQuery = _db.EmployeeInfo
            .AsNoTracking()
            .Where(e => e.PostingStatus == PostingStatus.Servings
                     && e.OrgId      != null
                     && e.MemberType != null);
        if (allowedEmployeeIds != null)
            heldQuery = allowedEmployeeIds.Count == 0
                ? heldQuery.Where(_ => false)
                : heldQuery.Where(e => allowedEmployeeIds.Contains(e.EmployeeID));
        if (allowedMemberTypeIds != null)
            heldQuery = heldQuery.Where(e => allowedMemberTypeIds.Contains(e.MemberType!.Value));

        var heldRaw = await heldQuery
            .GroupBy(e => new { OrgId = e.OrgId!.Value, MemberTypeId = e.MemberType!.Value })
            .Select(g => new { g.Key.OrgId, g.Key.MemberTypeId, Held = g.Count() })
            .ToListAsync(ct);
        var heldDict = heldRaw.ToDictionary(x => (x.OrgId, x.MemberTypeId), x => x.Held);

        // Posted Out: count of PermanentPostingMORecord rows where the posted-out
        // employee's PostingStatus != ExMember, grouped by (EmployeeInfo.OrgId, MemberType).
        // Same in-flight semantics used in the overall manpower-summary Posting Out column.
        // Respects RAB-unit scope via allowedEmployeeIds.
        var postedOutQuery = from r in _db.PermanentPostingMORecord.AsNoTracking()
                             join e in _db.EmployeeInfo.AsNoTracking() on r.PostedOutEmployeeId equals e.EmployeeID
                             where e.PostingStatus != PostingStatus.ExMember
                                && e.OrgId != null
                                && e.MemberType != null
                             select new { e.EmployeeID, OrgId = e.OrgId!.Value, MemberTypeId = e.MemberType!.Value };

        if (allowedEmployeeIds != null)
            postedOutQuery = allowedEmployeeIds.Count == 0
                ? postedOutQuery.Where(_ => false)
                : postedOutQuery.Where(x => allowedEmployeeIds.Contains(x.EmployeeID));
        if (allowedMemberTypeIds != null)
            postedOutQuery = postedOutQuery.Where(x => allowedMemberTypeIds.Contains(x.MemberTypeId));

        var postedOutRaw = await postedOutQuery
            .GroupBy(x => new { x.OrgId, x.MemberTypeId })
            .Select(g => new { g.Key.OrgId, g.Key.MemberTypeId, Count = g.Count() })
            .ToListAsync(ct);
        var postedOutDict = postedOutRaw.ToDictionary(x => (x.OrgId, x.MemberTypeId), x => x.Count);

        // 7. Build one block per org. We emit a row for every member type *configured*
        //    against the org via basic-setup/mother-org-rank (rank.ParentCodeId). If an org
        //    has no ranks configured yet we fall back to every active EmployeeType, so the
        //    org still appears in the report (Auth/Held default to 0 when no data exists).
        var blocks = new List<MemberTypeWiseOrgBlock>();

        foreach (var org in orgs)
        {
            var configuredMts = configuredMemberTypesByOrg.GetValueOrDefault(org.OrgId);
            var orgMemberTypes = (configuredMts != null && configuredMts.Count > 0)
                ? memberTypes.Where(mt => configuredMts.Contains(mt.CodeId))
                : memberTypes;

            var rows = new List<MemberTypeWiseRow>();
            foreach (var mt in orgMemberTypes)
            {
                int auth = authDict.GetValueOrDefault((org.OrgId, mt.CodeId));
                int held = heldDict.GetValueOrDefault((org.OrgId, mt.CodeId));
                int def = Math.Max(0, auth - held);
                int sur = Math.Max(0, held - auth);

                rows.Add(new MemberTypeWiseRow
                {
                    MemberTypeId     = mt.CodeId,
                    MemberTypeName   = mt.CodeValueEN ?? string.Empty,
                    MemberTypeNameBN = mt.CodeValueBN ?? string.Empty,
                    Auth             = auth,
                    Held             = held,
                    Def              = def,
                    Sur              = sur,
                    PostedOut        = postedOutDict.GetValueOrDefault((org.OrgId, mt.CodeId)),
                    Remarks          = string.Empty
                });
            }

            if (rows.Count == 0) continue;

            int stAuth = rows.Sum(r => r.Auth);
            int stHeld = rows.Sum(r => r.Held);
            int stDef  = rows.Sum(r => r.Def);
            int stSur  = rows.Sum(r => r.Sur);
            int stOut  = rows.Sum(r => r.PostedOut);

            blocks.Add(new MemberTypeWiseOrgBlock
            {
                OrgId     = org.OrgId,
                OrgName   = org.OrgNameEN ?? string.Empty,
                OrgNameBN = org.OrgNameBN ?? string.Empty,
                Rows      = rows,
                Subtotal  = new MemberTypeWiseRow
                {
                    Auth      = stAuth,
                    Held      = stHeld,
                    Def       = stDef,
                    Sur       = stSur,
                    PostedOut = stOut
                }
            });
        }

        // 8. Grand total
        int gtAuth = blocks.Sum(b => b.Subtotal.Auth);
        int gtHeld = blocks.Sum(b => b.Subtotal.Held);
        int gtDef  = blocks.Sum(b => b.Subtotal.Def);
        int gtSur  = blocks.Sum(b => b.Subtotal.Sur);
        int gtOut  = blocks.Sum(b => b.Subtotal.PostedOut);

        return new MemberTypeWiseManpowerResponse
        {
            Orgs = blocks,
            GrandTotal = new MemberTypeWiseRow
            {
                Auth      = gtAuth,
                Held      = gtHeld,
                Def       = gtDef,
                Sur       = gtSur,
                PostedOut = gtOut
            },
            AccessibleRabUnitNames      = accessibleUnitNamesEN,
            AccessibleRabUnitNamesBN    = accessibleUnitNamesBN,
            AccessibleMemberTypeNames   = accessibleMemberTypeNamesEN,
            AccessibleMemberTypeNamesBN = accessibleMemberTypeNamesBN
        };
    }

    /// <summary>
    /// Expands a set of seed CommonCode IDs to include every descendant via ParentCodeId,
    /// breadth-first. The seed set itself is included in the result.
    /// </summary>
    private async Task<List<int>> ExpandToDescendantCodeIdsAsync(List<int> seedIds, CancellationToken ct)
    {
        var all = new HashSet<int>(seedIds);
        var frontier = new List<int>(seedIds);

        while (frontier.Count > 0)
        {
            var children = await _db.CommonCode
                .AsNoTracking()
                .Where(c => c.ParentCodeId != null && frontier.Contains(c.ParentCodeId.Value))
                .Select(c => c.CodeId)
                .ToListAsync(ct);

            var newOnes = children.Where(id => all.Add(id)).ToList();
            if (newOnes.Count == 0) break;
            frontier = newOnes;
        }

        return all.ToList();
    }
}
