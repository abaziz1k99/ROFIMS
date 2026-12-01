using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using ViewModels;

namespace Repositories;

public class EmployeeServiceOverviewQuery : IEmployeeServiceOverviewQuery
{
    private readonly Entity _db;

    private static readonly string[] RabOrgCodeTypes =
    {
        "RabUnit", "RABUNIT", "RabWing", "RABWING", "RabBranch", "RABBRANCH", "RabSubBranch", "RABSUBBRANCH",
        "RabSection", "RABSECTION", "RabSubSection", "RABSUBSECTION"
    };

    public EmployeeServiceOverviewQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<EmployeeServiceOverview>> GetServingMembersAsync(CancellationToken cancellationToken = default)
    {
        return await _db.VwEmployeeServiceOverview
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Servings)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Fills AllRemarks/AllRemarksBN on the page rows from vw_MemberAllRemarks —
    /// present status + posted-out + inter-posting joining + leave + temp move + additional,
    /// each on its own line (EN and BN built separately; AdditionalRemarks is
    /// language-neutral). One page-scoped indexed query keyed by EmployeeID.
    /// </summary>
    private async Task EnrichAllRemarksAsync(List<EmployeeServiceOverview> items, CancellationToken cancellationToken)
    {
        if (items == null || items.Count == 0) return;
        var empIds = items.Select(i => i.EmployeeID).Distinct().ToList();
        var rows = await _db.VwMemberAllRemarks
            .AsNoTracking()
            .Where(r => empIds.Contains(r.EmployeeId))
            .ToListAsync(cancellationToken);
        var byEmp = rows.ToDictionary(r => r.EmployeeId);

        // A lone remark reads fine bare. Two or more stacked in a narrow cell run
        // together with no visible boundary (worst in Bangla, where the script has
        // no capitals to mark a new line), so bullet them once there is more than one.
        static string JoinLines(params string[] parts)
        {
            var lines = parts.Where(p => !string.IsNullOrWhiteSpace(p)).ToList();
            return lines.Count <= 1
                ? string.Join("\n", lines)
                : string.Join("\n", lines.Select(l => "• " + l.Trim()));
        }

        foreach (var it in items)
        {
            if (!byEmp.TryGetValue(it.EmployeeID, out var r)) continue;
            it.AllRemarks   = JoinLines(r.PresentStatusRemark,   r.PostedOutRemark,   r.InterPostingJoiningRemark,   r.LeaveRemark,   r.MoveOrderRemark,   r.OfficeOrderRemark,   r.RTURemark,   r.AdditionalRemarks);
            it.AllRemarksBN = JoinLines(r.PresentStatusRemarkBN, r.PostedOutRemarkBN, r.InterPostingJoiningRemarkBN, r.LeaveRemarkBN, r.MoveOrderRemarkBN, r.OfficeOrderRemarkBN, r.RTURemarkBN, r.AdditionalRemarks);
        }
    }

    public async Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetServingMembersPaginatedAsync(int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, List<int>? allowedRabUnitIds, CancellationToken cancellationToken = default)
    {
        var filtered = _db.VwEmployeeServiceOverview
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Servings);

        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count > 0)
            filtered = filtered.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            // `allowedRabUnitIds` is the DESCENDANT CLOSURE of the user's selected
            // nodes (see IIdentityUserRabUnitAccessQuery.GetAccessibleOrgNodeIdsAsync).
            // An employee is in scope if ANY of their assigned hierarchy levels
            // matches the closure — that's what lets a "Branch X" pick include
            // employees tagged at Branch X (or any Sub-Branch / Section / Sub-Section
            // beneath X) while excluding the rest of the parent Unit.
            filtered = filtered.Where(v =>
                   (v.OrganogramPlacementCodeId != null && allowedRabUnitIds.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId       != null && allowedRabUnitIds.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId          != null && allowedRabUnitIds.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId        != null && allowedRabUnitIds.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId           != null && allowedRabUnitIds.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId             != null && allowedRabUnitIds.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId                 != null && allowedRabUnitIds.Contains(v.RABUnitId.Value)));
        }

        // Sort: MotherOrg.SortOrder → Rank.SortOrder → Corps.SortOrder → Trade.SortOrder,
        // then EmployeeID. Those four keys tie for thousands of rows (e.g. every Maj/Inf),
        // and OFFSET/FETCH over a non-unique ORDER BY lets SQL Server return a row on two
        // different pages while skipping another. EmployeeID makes the order total, so
        // paging is stable.
        var ordered = filtered
            .OrderBy(v => _db.MotherOrg.Where(o => o.OrgId == v.MotherOrganizationId).Select(o => o.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.ArmyRankId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.CorpsId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => _db.CommonCode.Where(c => c.CodeId == v.TradeId).Select(c => c.SortOrder).FirstOrDefault() ?? int.MaxValue)
            .ThenBy(v => v.EmployeeID);

        var totalCount = await ordered.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<EmployeeServiceOverview>(), 0);

        var page = Math.Max(1, pageNo);
        var take = Math.Max(1, Math.Min(100, rowPerPage));
        var items = await ordered
            .Skip((page - 1) * take)
            .Take(take)
            .ToListAsync(cancellationToken);

        await EnrichAllRemarksAsync(items, cancellationToken);
        return (items, totalCount);
    }

    public async Task<int> GetServingMembersCountAsync(List<int>? allowedMemberTypeIds, List<int>? allowedRabUnitIds, CancellationToken cancellationToken = default)
    {
        var filtered = _db.VwEmployeeServiceOverview
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Servings);

        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count > 0)
            filtered = filtered.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            filtered = filtered.Where(v =>
                   (v.OrganogramPlacementCodeId != null && allowedRabUnitIds.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId       != null && allowedRabUnitIds.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId          != null && allowedRabUnitIds.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId        != null && allowedRabUnitIds.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId           != null && allowedRabUnitIds.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId             != null && allowedRabUnitIds.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId                 != null && allowedRabUnitIds.Contains(v.RABUnitId.Value)));
        }

        return await filtered.CountAsync(cancellationToken);
    }

    public async Task<(List<EmployeeServiceOverview> Items, int TotalCount)> GetServingMembersPaginatedWithFilterAsync(ServingMemberFilterRequest filter, int pageNo, int rowPerPage, List<int>? allowedMemberTypeIds, List<int>? allowedRabUnitIds, CancellationToken cancellationToken = default)
    {
        var baseQuery = _db.VwServingMemberFilter
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Servings);

        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            // Descendant closure scope (see comment on GetServingMembersPaginatedAsync).
            baseQuery = baseQuery.Where(v =>
                   (v.OrganogramPlacementCodeId != null && allowedRabUnitIds.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId       != null && allowedRabUnitIds.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId          != null && allowedRabUnitIds.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId        != null && allowedRabUnitIds.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId           != null && allowedRabUnitIds.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId             != null && allowedRabUnitIds.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId                 != null && allowedRabUnitIds.Contains(v.RABUnitId.Value)));
        }

        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.QuickSearch))
            {
                // Single-box quick search from the results header: Service ID OR RAB ID.
                var q = filter.QuickSearch.Trim();
                baseQuery = baseQuery.Where(v =>
                    (v.ServiceId != null && v.ServiceId.Contains(q)) ||
                    (v.RABID != null && v.RABID.Contains(q)));
            }
            if (!string.IsNullOrWhiteSpace(filter.RabId))
                baseQuery = baseQuery.Where(v => v.RABID != null && v.RABID.Contains(filter.RabId));
            if (!string.IsNullOrWhiteSpace(filter.ServiceId))
                baseQuery = baseQuery.Where(v => v.ServiceId != null && v.ServiceId.Contains(filter.ServiceId));
            if (!string.IsNullOrWhiteSpace(filter.NidId))
                baseQuery = baseQuery.Where(v =>
                    (v.NID != null && v.NID.Contains(filter.NidId)) ||
                    (v.NIDOld != null && v.NIDOld.Contains(filter.NidId)));
            if (!string.IsNullOrWhiteSpace(filter.NameBangla))
                baseQuery = baseQuery.Where(v => v.NameBangla != null && v.NameBangla.Contains(filter.NameBangla));
            if (!string.IsNullOrWhiteSpace(filter.NameEnglish))
                baseQuery = baseQuery.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(filter.NameEnglish));
            if (filter.MotherOrganizationId.HasValue && filter.MotherOrganizationId.Value > 0)
                baseQuery = baseQuery.Where(v => v.MotherOrganizationId == filter.MotherOrganizationId.Value);
            if (filter.RabUnitId.HasValue && filter.RabUnitId.Value > 0)
                baseQuery = baseQuery.Where(v => v.RABUnitId == filter.RabUnitId.Value);
            if (filter.RankId.HasValue && filter.RankId.Value > 0)
                baseQuery = baseQuery.Where(v => v.ArmyRankId == filter.RankId.Value);
            if (filter.CorpsId.HasValue && filter.CorpsId.Value > 0)
                baseQuery = baseQuery.Where(v => v.CorpsId == filter.CorpsId.Value);
            if (filter.TradeId.HasValue && filter.TradeId.Value > 0)
                baseQuery = baseQuery.Where(v => v.TradeId == filter.TradeId.Value);
            // Duration From/To: filter by current RAB posting (PreviousRABServiceInfo IsCurrentlyActive=1) ServiceFrom/ServiceTo overlap
            if (filter.JoiningDateFrom.HasValue)
                baseQuery = baseQuery.Where(v => v.RABServiceTo == null || v.RABServiceTo >= filter.JoiningDateFrom.Value);
            if (filter.JoiningDateTo.HasValue)
                baseQuery = baseQuery.Where(v => v.RABServiceFrom == null || v.RABServiceFrom <= filter.JoiningDateTo.Value);
            if (filter.PermanentDistrictType.HasValue && filter.PermanentDistrictType.Value > 0)
                baseQuery = baseQuery.Where(v => v.PermanentDistrictType == filter.PermanentDistrictType.Value);
            if (filter.WifePermanentDistrictType.HasValue && filter.WifePermanentDistrictType.Value > 0)
            {
                // A member can have multiple wives; the view only projects ONE wife's
                // permanent district (OUTER APPLY TOP 1), so a direct == comparison
                // misses members whose other wife matches. Match if ANY active
                // WifePermanent address has the selected district.
                var wifeDistrict = filter.WifePermanentDistrictType.Value;
                baseQuery = baseQuery.Where(v => _db.AddressInfo.Any(a =>
                    a.EmployeeID == v.EmployeeID
                    && (a.LocationType == "SpousePermanent" || a.LocationType == "WifePermanent")
                    && a.Active
                    && a.DistrictType == wifeDistrict));
            }
            if (filter.AppointmentId.HasValue && filter.AppointmentId.Value > 0)
                baseQuery = baseQuery.Where(v => v.AppointmentId == filter.AppointmentId.Value);
            if (filter.OrganogramNodeCodeId.HasValue && filter.OrganogramNodeCodeId.Value > 0)
            {
                // Filter only members directly assigned to this specific node, not subtree members
                baseQuery = baseQuery.Where(v =>
                    v.OrganogramPlacementCodeId == filter.OrganogramNodeCodeId.Value);
            }
        }

        // Sort: MotherOrg.SortOrder → Rank.SortOrder → Corps.SortOrder → Trade.SortOrder,
        // then EmployeeID as the tiebreaker that makes the order total — without it the
        // thousands of rows sharing those four keys can shuffle between OFFSET/FETCH
        // calls, so the same member surfaces on two pages and another never appears.
        // Sort-order values are projected by the view (vw_ServingMemberFilter) so this
        // is a plain ORDER BY rather than four correlated subqueries.
        var ordered = baseQuery
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
            .ThenBy(v => v.EmployeeID);

        var totalCount = await ordered.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<EmployeeServiceOverview>(), 0);

        var page = Math.Max(1, pageNo);
        var take = Math.Max(1, Math.Min(100, rowPerPage));
        var list = await ordered
            .Skip((page - 1) * take)
            .Take(take)
            .Select(v => new EmployeeServiceOverview
            {
                EmployeeID = v.EmployeeID,
                ServiceId = v.ServiceId,
                RabId = v.RABID,
                PrefixId = v.PrefixId,
                Prefix = v.Prefix,
                NameEnglish = v.NameEnglish,
                AppointmentId = v.AppointmentId,
                Appointment = v.Appointment,
                MemberTypeId = v.MemberTypeId,
                MemberType = v.MemberType,
                MotherOrganizationId = v.MotherOrganizationId,
                MotherOrganization = v.MotherOrganization,
                ArmyRankId = v.ArmyRankId,
                ArmyRank = v.ArmyRank,
                CorpsId = v.CorpsId,
                Corps = v.Corps,
                TradeId = v.TradeId,
                Trade = v.Trade,
                TradeRemarks = v.TradeRemarks,
                GenderId = v.GenderId,
                Gender = v.Gender,
                DateOfCommission = v.DateOfCommission,
                DateOfJoiningInServiceTraining = v.DateOfJoiningInServiceTraining,
                MotherUnitId = v.MotherUnitId,
                MotherUnit = v.MotherUnit,
                Location = v.Location,
                RABUnitId = v.RABUnitId,
                RABUnit = v.RABUnit,
                Status = v.Status,
                PostingStatus = v.PostingStatus,
                IsSendingNotesheetStatus = v.IsSendingNotesheetStatus,
                InterPostingRemark = v.InterPostingRemark,
                InterPostingRemarkType = v.InterPostingRemarkType,
                JoiningDate = v.JoiningDate,
                PermanentDistrictType = v.PermanentDistrictType,
                PermanentDistrictTypeName = v.PermanentDistrictTypeName,
                RABWingCodeId = v.RABWingCodeId,
                RABBranchCodeId = v.RABBranchCodeId,
                RABSubBranchCodeId = v.RABSubBranchCodeId,
                RABSectionCodeId = v.RABSectionCodeId,
                RABSubSectionCodeId = v.RABSubSectionCodeId,
                OrganogramPlacementCodeId = v.OrganogramPlacementCodeId
            })
            .ToListAsync(cancellationToken);

        await EnrichAllRemarksAsync(list, cancellationToken);
        return (list, totalCount);
    }

    public async Task<List<OrganogramCountItem>> GetServingOrganogramCountsAsync(CancellationToken cancellationToken = default)
    {
        var directCounts = await _db.VwServingMemberFilter
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Servings && v.OrganogramPlacementCodeId != null)
            .GroupBy(v => v.OrganogramPlacementCodeId!.Value)
            .Select(g => new { CodeId = g.Key, Cnt = g.Count() })
            .ToListAsync(cancellationToken);

        var orgRows = await _db.CommonCode
            .AsNoTracking()
            .Where(c => RabOrgCodeTypes.Contains(c.CodeType))
            .Select(c => new { c.CodeId, c.ParentCodeId })
            .ToListAsync(cancellationToken);

        var parentByCodeId = orgRows.ToDictionary(x => x.CodeId, x => x.ParentCodeId);

        var rollup = new Dictionary<int, int>();
        foreach (var row in directCounts)
        {
            int? cur = row.CodeId;
            var cnt = row.Cnt;
            var guard = 0;
            while (cur != null && guard++ < 500)
            {
                var id = cur.Value;
                rollup[id] = rollup.GetValueOrDefault(id) + cnt;
                if (!parentByCodeId.TryGetValue(id, out var p))
                    break;
                cur = p;
            }
        }

        return rollup
            .Select(kv => new OrganogramCountItem { CodeId = kv.Key, ServingCount = kv.Value })
            .OrderBy(x => x.CodeId)
            .ToList();
    }

    public async Task<EmployeeAccessPlacementDto?> GetEmployeeAccessPlacementAsync(int employeeId, CancellationToken cancellationToken = default)
    {
        return await _db.VwEmployeeServiceOverview
            .AsNoTracking()
            .Where(v => v.EmployeeID == employeeId)
            .Select(v => new EmployeeAccessPlacementDto
            {
                EmployeeID = v.EmployeeID,
                MemberTypeId = v.MemberTypeId,
                RABUnitId = v.RABUnitId,
                RABWingCodeId = v.RABWingCodeId,
                RABBranchCodeId = v.RABBranchCodeId,
                RABSubBranchCodeId = v.RABSubBranchCodeId,
                RABSectionCodeId = v.RABSectionCodeId,
                RABSubSectionCodeId = v.RABSubSectionCodeId,
                OrganogramPlacementCodeId = v.OrganogramPlacementCodeId
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<HashSet<int>> GetAccessibleEmployeeIdsAsync(
        IReadOnlyCollection<int> employeeIds,
        IReadOnlyCollection<int> allowedOrgNodeIds,
        CancellationToken cancellationToken = default)
    {
        if (employeeIds == null || employeeIds.Count == 0
            || allowedOrgNodeIds == null || allowedOrgNodeIds.Count == 0)
            return new HashSet<int>();

        // Materialise into local lists once so EF can translate Contains() to IN(…).
        var empIdList = employeeIds.Distinct().ToList();
        var allowedList = allowedOrgNodeIds.Distinct().ToList();

        // Single round-trip: presently-serving AND any hierarchy level falls in
        // the closure. Mirrors the OR-chain used by
        // GetServingMembersPaginatedAsync (the list page) so behaviour stays
        // consistent across endpoints.
        var matching = await _db.VwEmployeeServiceOverview
            .AsNoTracking()
            .Where(v => empIdList.Contains(v.EmployeeID)
                && v.PostingStatus == PostingStatus.Servings
                && (
                    (v.OrganogramPlacementCodeId != null && allowedList.Contains(v.OrganogramPlacementCodeId.Value))
                 || (v.RABSubSectionCodeId       != null && allowedList.Contains(v.RABSubSectionCodeId.Value))
                 || (v.RABSectionCodeId          != null && allowedList.Contains(v.RABSectionCodeId.Value))
                 || (v.RABSubBranchCodeId        != null && allowedList.Contains(v.RABSubBranchCodeId.Value))
                 || (v.RABBranchCodeId           != null && allowedList.Contains(v.RABBranchCodeId.Value))
                 || (v.RABWingCodeId             != null && allowedList.Contains(v.RABWingCodeId.Value))
                 || (v.RABUnitId                 != null && allowedList.Contains(v.RABUnitId.Value))
                ))
            .Select(v => v.EmployeeID)
            .ToListAsync(cancellationToken);

        return new HashSet<int>(matching);
    }

    private async Task<HashSet<int>> GetOrganogramSubtreeCodeIdsAsync(int rootId, CancellationToken cancellationToken)
    {
        var orgRows = await _db.CommonCode
            .AsNoTracking()
            .Where(c => RabOrgCodeTypes.Contains(c.CodeType))
            .Select(c => new { c.CodeId, c.ParentCodeId })
            .ToListAsync(cancellationToken);

        var childrenByParent = new Dictionary<int, List<int>>();
        foreach (var row in orgRows)
        {
            if (row.ParentCodeId == null) continue;
            var pid = row.ParentCodeId.Value;
            if (!childrenByParent.TryGetValue(pid, out var list))
            {
                list = new List<int>();
                childrenByParent[pid] = list;
            }

            list.Add(row.CodeId);
        }

        var result = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(rootId);
        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            if (!result.Add(id)) continue;
            if (childrenByParent.TryGetValue(id, out var kids))
            {
                foreach (var k in kids) queue.Enqueue(k);
            }
        }

        return result;
    }
}
