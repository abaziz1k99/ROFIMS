using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Model.Enums;
using rab.Models;

namespace Repositories;

public class SupernumeraryListQuery : ISupernumeraryListQuery
{
    private readonly Entity _db;

    public SupernumeraryListQuery(Entity db)
    {
        _db = db;
    }

    public async Task<List<EmployeeList>> GetByOrgIdsAndMemberTypeAsync(
        List<int> orgIds,
        int memberTypeId,
        CancellationToken cancellationToken = default)
    {
        if (orgIds == null || orgIds.Count == 0)
            return new List<EmployeeList>();

        // Filter by PostingStatus = Supernumerary only (and org/member type). No RAB ID filter — all supernumerary employees.
        // Sort: Mother Organization sort order, then Rank sort order, then Date of Joining.
        return await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Supernumerary
                && v.OrgId != null && orgIds.Contains(v.OrgId.Value) && v.MemberTypeId == memberTypeId)
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
            .ThenBy(v => v.JoiningDate ?? DateOnly.MaxValue)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EmployeeList>> GetByFiltersAsync(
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
        CancellationToken cancellationToken = default)
    {
        var baseQuery = _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Supernumerary);

        // Org-scope: vw_EmployeeList has no hierarchy code columns, so the caller
        // precomputes the in-scope EmployeeID closure against vw_ServingMemberFilter
        // (see GetEmployeeIdsByOrgScopeAsync). null = no org restriction (full access);
        // non-null restricts to that set (empty set legitimately yields no rows).
        if (allowedEmployeeIds != null)
        {
            var empIdList = allowedEmployeeIds as List<int> ?? allowedEmployeeIds.ToList();
            baseQuery = baseQuery.Where(v => empIdList.Contains(v.EmployeeID));
        }

        if (orgIds != null && orgIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.OrgId != null && orgIds.Contains(v.OrgId.Value));
        if (memberTypeIds != null && memberTypeIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.MemberTypeId != null && memberTypeIds.Contains(v.MemberTypeId.Value));
        if (rankId.HasValue)
            baseQuery = baseQuery.Where(v => v.RankId == rankId.Value);
        if (tradeId.HasValue)
            baseQuery = baseQuery.Where(v => v.TradeId == tradeId.Value);
        if (joiningDateFrom.HasValue)
            baseQuery = baseQuery.Where(v => v.JoiningDate != null && v.JoiningDate.Value >= joiningDateFrom.Value);
        if (joiningDateTo.HasValue)
            baseQuery = baseQuery.Where(v => v.JoiningDate != null && v.JoiningDate.Value <= joiningDateTo.Value);
        if (joiningDateInRABFrom.HasValue)
            baseQuery = baseQuery.Where(v => v.JoiningDateInRAB != null && v.JoiningDateInRAB.Value >= joiningDateInRABFrom.Value);
        if (joiningDateInRABTo.HasValue)
            baseQuery = baseQuery.Where(v => v.JoiningDateInRAB != null && v.JoiningDateInRAB.Value <= joiningDateInRABTo.Value);
        if (createdDateFrom.HasValue)
        {
            var from = new DateTimeOffset(createdDateFrom.Value.Year, createdDateFrom.Value.Month, createdDateFrom.Value.Day, 0, 0, 0, TimeSpan.Zero);
            baseQuery = baseQuery.Where(v => v.CreatedDate != null && v.CreatedDate.Value >= from);
        }
        if (createdDateTo.HasValue)
        {
            var to = new DateTimeOffset(createdDateTo.Value.Year, createdDateTo.Value.Month, createdDateTo.Value.Day, 23, 59, 59, TimeSpan.Zero);
            baseQuery = baseQuery.Where(v => v.CreatedDate != null && v.CreatedDate.Value <= to);
        }
        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        return await baseQuery
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
            .ThenBy(v => v.JoiningDate ?? DateOnly.MaxValue)
            .ToListAsync(cancellationToken);
    }

    public async Task<HashSet<int>?> GetEmployeeIdsByOrgScopeAsync(
        List<int>? allowedRabUnitIds,
        CancellationToken cancellationToken = default)
    {
        // Empty / null selection = no org restriction (full access). Mirrors the
        // serving-members semantics where an empty closure means "unrestricted".
        if (allowedRabUnitIds == null || allowedRabUnitIds.Count == 0)
            return null;

        // `allowedRabUnitIds` is the DESCENDANT CLOSURE of the user's selected nodes.
        // An employee is in scope if ANY of their assigned hierarchy levels matches the
        // closure — identical OR-chain to EmployeeServiceOverviewQuery (serving members).
        var ids = await _db.VwServingMemberFilter
            .AsNoTracking()
            .Where(v =>
                   (v.OrganogramPlacementCodeId != null && allowedRabUnitIds.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId       != null && allowedRabUnitIds.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId          != null && allowedRabUnitIds.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId        != null && allowedRabUnitIds.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId           != null && allowedRabUnitIds.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId             != null && allowedRabUnitIds.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId                 != null && allowedRabUnitIds.Contains(v.RABUnitId.Value)))
            .Select(v => v.EmployeeID)
            .ToListAsync(cancellationToken);

        return new HashSet<int>(ids);
    }

    public async Task<(List<EmployeeList> Items, int TotalCount)> GetByOrgIdsAndMemberTypePaginatedAsync(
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
        CancellationToken cancellationToken = default)
    {
        // Build the shared query via GetByPostingStatusPaginatedAsync, then apply date filters on top
        var baseQuery = _db.VwServingMemberFilter
            .AsNoTracking()
            .Where(v => v.PostingStatus == PostingStatus.Supernumerary);

        // Member-type access scope: non-null/non-empty restricts to the caller's
        // allowed member types (fail-closed is enforced in the handler before the call).
        if (allowedMemberTypeIds != null && allowedMemberTypeIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.MemberTypeId != null && allowedMemberTypeIds.Contains(v.MemberTypeId.Value));

        // Org-tree access scope: empty = no restriction (full access). Non-empty =
        // restrict to records matching ANY of the user's selected nodes OR descendants.
        // Identical OR-chain to EmployeeServiceOverviewQuery (serving members).
        if (allowedRabUnitIds != null && allowedRabUnitIds.Count > 0)
        {
            baseQuery = baseQuery.Where(v =>
                   (v.OrganogramPlacementCodeId != null && allowedRabUnitIds.Contains(v.OrganogramPlacementCodeId.Value))
                || (v.RABSubSectionCodeId       != null && allowedRabUnitIds.Contains(v.RABSubSectionCodeId.Value))
                || (v.RABSectionCodeId          != null && allowedRabUnitIds.Contains(v.RABSectionCodeId.Value))
                || (v.RABSubBranchCodeId        != null && allowedRabUnitIds.Contains(v.RABSubBranchCodeId.Value))
                || (v.RABBranchCodeId           != null && allowedRabUnitIds.Contains(v.RABBranchCodeId.Value))
                || (v.RABWingCodeId             != null && allowedRabUnitIds.Contains(v.RABWingCodeId.Value))
                || (v.RABUnitId                 != null && allowedRabUnitIds.Contains(v.RABUnitId.Value)));
        }

        if (orgIds != null && orgIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.MotherOrganizationId != null && orgIds.Contains(v.MotherOrganizationId.Value));
        if (memberTypeId.HasValue)
            baseQuery = baseQuery.Where(v => v.MemberTypeId == memberTypeId.Value);
        if (rankId.HasValue)
            baseQuery = baseQuery.Where(v => v.ArmyRankId == rankId.Value);
        if (tradeId.HasValue)
            baseQuery = baseQuery.Where(v => v.TradeId == tradeId.Value);
        if (corpsId.HasValue)
            baseQuery = baseQuery.Where(v => v.CorpsId == corpsId.Value);
        if (permanentDistrictType.HasValue)
            baseQuery = baseQuery.Where(v => v.PermanentDistrictType == permanentDistrictType.Value);
        if (wifePermanentDistrictType.HasValue)
            baseQuery = baseQuery.Where(v => v.WifePermanentDistrictType == wifePermanentDistrictType.Value);
        if (!string.IsNullOrWhiteSpace(serviceId))
            baseQuery = baseQuery.Where(v => v.ServiceId != null && v.ServiceId.Contains(serviceId));
        if (!string.IsNullOrWhiteSpace(rabId))
            baseQuery = baseQuery.Where(v => v.RABID != null && v.RABID.Contains(rabId));
        if (!string.IsNullOrWhiteSpace(nameEnglish))
            baseQuery = baseQuery.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(nameEnglish));
        if (joiningDateFrom.HasValue)
            baseQuery = baseQuery.Where(v => v.JoiningDate != null && v.JoiningDate.Value >= joiningDateFrom.Value);
        if (joiningDateTo.HasValue)
            baseQuery = baseQuery.Where(v => v.JoiningDate != null && v.JoiningDate.Value <= joiningDateTo.Value);

        // Sort: MotherOrg.SortOrder → Rank.SortOrder → Corps.SortOrder → Trade.SortOrder
        // (sort-order values are projected by vw_ServingMemberFilter; nulls sort last).
        var ordered = baseQuery
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue);

        var totalCount = await ordered.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<EmployeeList>(), 0);

        var page = Math.Max(1, pageNo);
        var take = Math.Max(1, Math.Min(100, rowPerPage));
        var rows = await ordered
            .Skip((page - 1) * take)
            .Take(take)
            .ToListAsync(cancellationToken);

        var items = rows.Select(v => new EmployeeList
        {
            EmployeeID = v.EmployeeID,
            ServiceId = v.ServiceId,
            FullNameEN = v.NameEnglish,
            OfficerType = v.MemberTypeId,
            MemberTypeId = v.MemberTypeId,
            OrgId = v.MotherOrganizationId,
            JoiningDate = v.JoiningDate,
            PostingStatus = v.PostingStatus,
            RABID = v.RABID,
            RankId = v.ArmyRankId,
            TradeId = v.TradeId,
            PrefixName = v.Prefix,
            RankName = v.ArmyRank,
            CorpsName = v.Corps,
            TradeName = v.Trade,
            MotherUnitName = v.MotherOrganization
        }).ToList();

        return (items, totalCount);
    }

    public async Task<(List<EmployeeList> Items, int TotalCount)> GetByPostingStatusPaginatedAsync(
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
        CancellationToken cancellationToken = default)
    {
        // Use vw_ServingMemberFilter which has CorpsId, district fields for all employees
        var baseQuery = _db.VwServingMemberFilter
            .AsNoTracking()
            .Where(v => v.PostingStatus == postingStatus);

        if (orgIds != null && orgIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.MotherOrganizationId != null && orgIds.Contains(v.MotherOrganizationId.Value));
        if (memberTypeId.HasValue)
            baseQuery = baseQuery.Where(v => v.MemberTypeId == memberTypeId.Value);
        if (rankId.HasValue)
            baseQuery = baseQuery.Where(v => v.ArmyRankId == rankId.Value);
        if (tradeId.HasValue)
            baseQuery = baseQuery.Where(v => v.TradeId == tradeId.Value);
        if (corpsId.HasValue)
            baseQuery = baseQuery.Where(v => v.CorpsId == corpsId.Value);
        if (permanentDistrictType.HasValue)
            baseQuery = baseQuery.Where(v => v.PermanentDistrictType == permanentDistrictType.Value);
        if (wifePermanentDistrictType.HasValue)
            baseQuery = baseQuery.Where(v => v.WifePermanentDistrictType == wifePermanentDistrictType.Value);
        if (!string.IsNullOrWhiteSpace(serviceId))
            baseQuery = baseQuery.Where(v => v.ServiceId != null && v.ServiceId.Contains(serviceId));
        if (!string.IsNullOrWhiteSpace(rabId))
            baseQuery = baseQuery.Where(v => v.RABID != null && v.RABID.Contains(rabId));
        if (!string.IsNullOrWhiteSpace(nameEnglish))
            baseQuery = baseQuery.Where(v => v.NameEnglish != null && v.NameEnglish.Contains(nameEnglish));

        // Sort: MotherOrg.SortOrder → Rank.SortOrder → Corps.SortOrder → Trade.SortOrder
        // (sort-order values are projected by vw_ServingMemberFilter; nulls sort last).
        var ordered = baseQuery
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue);

        var totalCount = await ordered.CountAsync(cancellationToken);
        if (totalCount == 0)
            return (new List<EmployeeList>(), 0);

        var page = Math.Max(1, pageNo);
        var take = Math.Max(1, Math.Min(100, rowPerPage));
        var rows = await ordered
            .Skip((page - 1) * take)
            .Take(take)
            .ToListAsync(cancellationToken);

        // Map ServingMemberFilterView → EmployeeList for API compatibility
        var items = rows.Select(v => new EmployeeList
        {
            EmployeeID = v.EmployeeID,
            ServiceId = v.ServiceId,
            FullNameEN = v.NameEnglish,
            OfficerType = v.MemberTypeId,
            MemberTypeId = v.MemberTypeId,
            OrgId = v.MotherOrganizationId,
            JoiningDate = v.JoiningDate,
            PostingStatus = v.PostingStatus,
            RABID = v.RABID,
            RankId = v.ArmyRankId,
            TradeId = v.TradeId,
            PrefixName = v.Prefix,
            RankName = v.ArmyRank,
            CorpsName = v.Corps,
            TradeName = v.Trade,
            MotherUnitName = v.MotherOrganization
        }).ToList();

        return (items, totalCount);
    }

    public async Task<List<EmployeeList>> GetByIsSendingNotesheetStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(status))
            return new List<EmployeeList>();
        return await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.IsSendingNotesheetStatus == status)
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
            .ThenBy(v => v.JoiningDate ?? DateOnly.MaxValue)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EmployeeList>> GetServingEmployeesAvailableForPostingAsync(CancellationToken cancellationToken = default)
    {
        return await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.PostingStatus == "Servings"
                     && (v.IsSendingNotesheetStatus == null || v.IsSendingNotesheetStatus == ""))
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
            .ThenBy(v => v.JoiningDate ?? DateOnly.MaxValue)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EmployeeList>> GetEmployeesMarkedForInterPostingAsync(CancellationToken cancellationToken = default)
    {
        // A marked member is hidden from the "available" list only while their LATEST inter
        // posting attempt is still ACTIVE (raw draft / note-sheet in progress / pending join).
        // Once it ends — joined (Received), joining cancelled, removed, or note-sheet cancelled —
        // they are free to be drafted again. The processing-status view already computes exactly
        // this per member: InterPostingStep is NULL when ended, a *Cancelled/Removed terminal
        // step when cancelled, and an active step otherwise.
        var activeStepEmpIds = _db.VwEmployeePostingProcessingStatus
            .Where(v => v.InterPostingStep != null
                     && v.InterPostingStep != "JoiningCancelled"
                     && v.InterPostingStep != "PostingOrderCancelled"
                     && v.InterPostingStep != "RemovedFromPosting")
            .Select(v => v.EmployeeId);

        return await _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.IsSendingNotesheetStatus == "draftInterPosting"
                     && !activeStepEmpIds.Contains(v.EmployeeID))
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
            .ThenBy(v => v.JoiningDate ?? DateOnly.MaxValue)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<EmployeeList>> GetByPostingStatusAsync(
        string postingStatus,
        List<int>? orgIds = null,
        int? memberTypeId = null,
        int? rankId = null,
        int? tradeId = null,
        CancellationToken cancellationToken = default)
    {
        var baseQuery = _db.VwEmployeeList
            .AsNoTracking()
            .Where(v => v.PostingStatus == postingStatus);

        if (orgIds != null && orgIds.Count > 0)
            baseQuery = baseQuery.Where(v => v.OrgId != null && orgIds.Contains(v.OrgId.Value));
        if (memberTypeId.HasValue)
            baseQuery = baseQuery.Where(v => v.MemberTypeId == memberTypeId.Value);
        if (rankId.HasValue)
            baseQuery = baseQuery.Where(v => v.RankId == rankId.Value);
        if (tradeId.HasValue)
            baseQuery = baseQuery.Where(v => v.TradeId == tradeId.Value);

        return await baseQuery
            .OrderBy(v => v.MotherOrgSortOrder ?? int.MaxValue)
            .ThenBy(v => v.RankSortOrder ?? int.MaxValue)
            .ThenBy(v => v.CorpsSortOrder ?? int.MaxValue)
            .ThenBy(v => v.TradeSortOrder ?? int.MaxValue)
            .ThenBy(v => v.JoiningDate ?? DateOnly.MaxValue)
            .ToListAsync(cancellationToken);
    }
}
