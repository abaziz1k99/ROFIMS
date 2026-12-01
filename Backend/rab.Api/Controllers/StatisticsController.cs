using Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Controllers;

[Authorize(AuthenticationSchemes = "Bearer")]
[Route("rab/api/[controller]/[action]")]
[ApiController]
    public class StatisticsController : ControllerBase
{
    private readonly IManpowerSummaryQuery          _manpowerSummary;
    private readonly IRankWiseManpowerQuery         _rankWiseManpower;
    private readonly IEquivalentNameWiseManpowerQuery _equivalentNameWiseManpower;
    private readonly IMotherUnitWiseManpowerQuery   _motherUnitWise;
    private readonly ICorpsWiseManpowerQuery        _corpsWise;
    private readonly ITradeWiseManpowerQuery        _tradeWise;
    private readonly IMemberTypeWiseManpowerQuery   _memberTypeWise;
    private readonly IUnitWiseBarChartQuery         _unitWiseBarChart;
    private readonly IUnitRankWiseManpowerQuery     _unitRankWise;
    private readonly IUnitTradeWiseManpowerQuery    _unitTradeWise;
    private readonly IUnitSpecialQualificationWiseManpowerQuery _unitSpecialQualWise;
    private readonly IIdentityUserRabUnitAccessQuery _rabUnitAccess;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccess;

    public StatisticsController(
        IManpowerSummaryQuery               manpowerSummary,
        IRankWiseManpowerQuery              rankWiseManpower,
        IEquivalentNameWiseManpowerQuery    equivalentNameWiseManpower,
        IMotherUnitWiseManpowerQuery        motherUnitWise,
        ICorpsWiseManpowerQuery             corpsWise,
        ITradeWiseManpowerQuery             tradeWise,
        IMemberTypeWiseManpowerQuery        memberTypeWise,
        IUnitWiseBarChartQuery              unitWiseBarChart,
        IUnitRankWiseManpowerQuery          unitRankWise,
        IUnitTradeWiseManpowerQuery         unitTradeWise,
        IUnitSpecialQualificationWiseManpowerQuery unitSpecialQualWise,
        IIdentityUserRabUnitAccessQuery     rabUnitAccess,
        IIdentityUserMemberTypeAccessQuery  memberTypeAccess)
    {
        _manpowerSummary  = manpowerSummary;
        _rankWiseManpower = rankWiseManpower;
        _equivalentNameWiseManpower = equivalentNameWiseManpower;
        _motherUnitWise   = motherUnitWise;
        _corpsWise        = corpsWise;
        _tradeWise        = tradeWise;
        _memberTypeWise   = memberTypeWise;
        _unitWiseBarChart  = unitWiseBarChart;
        _unitRankWise     = unitRankWise;
        _unitTradeWise    = unitTradeWise;
        _unitSpecialQualWise = unitSpecialQualWise;
        _rabUnitAccess    = rabUnitAccess;
        _memberTypeAccess = memberTypeAccess;
    }

    private string? GetCurrentUserId()
    {
        return User?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata")?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value
            ?? User?.FindFirst("Id")?.Value;
    }

    /// <summary>Raw org-tree picks (for display) + descendant closure (for filtering).</summary>
    private sealed record RabUnitScope(List<int>? SelectedNodeIds, List<int>? Closure);

    /// <summary>
    /// Resolves the caller's org-tree access. <see cref="RabUnitScope.SelectedNodeIds"/>
    /// are the admin's raw picks (any tree depth) for UI scope labels.
    /// <see cref="RabUnitScope.Closure"/> is the descendant closure used for data
    /// filtering — same source as presently-serving member scoping.
    /// Both are null when no rows are configured (= full access).
    /// </summary>
    private async Task<RabUnitScope> ResolveRabUnitScopeAsync()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
            return new RabUnitScope(null, null);

        var selected = await _rabUnitAccess.GetRabUnitIdsByUserIdAsync(userId);
        if (selected.Count == 0)
            return new RabUnitScope(null, null);

        var closure = await _rabUnitAccess.GetAccessibleOrgNodeIdsAsync(userId);
        return new RabUnitScope(selected, closure.Count == 0 ? null : closure);
    }

    /// <summary>Backward-compatible helper for queries that expand raw picks themselves.</summary>
    private async Task<List<int>?> ResolveAllowedRabUnitIdsAsync()
    {
        var scope = await ResolveRabUnitScopeAsync();
        return scope.SelectedNodeIds;
    }

    /// <summary>
    /// Resolves the current user's allowed Member-Type IDs. Returns null when
    /// the user has no rows configured (= no restriction, full access).
    /// </summary>
    private async Task<List<int>?> ResolveAllowedMemberTypeIdsAsync()
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId)) return null;
        var ids = await _memberTypeAccess.GetMemberTypeIdsByUserIdAsync(userId);
        return ids.Count == 0 ? null : ids;
    }

    /// <summary>
    /// Returns manpower summary (Auth, Held, Def, Sur) grouped by mother organisation,
    /// scoped to the current user's accessible org-tree nodes.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ManpowerSummaryResponse>> GetManpowerSummary(
        [FromQuery] int? rabCodeId = null)
    {
        var scope = await ResolveRabUnitScopeAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _manpowerSummary.GetManpowerSummaryAsync(
            scope.SelectedNodeIds, allowedMemberTypes, rabCodeId, scope.Closure);
        return Ok(result);
    }

    /// <summary>
    /// Same as <see cref="GetManpowerSummary"/> but the Auth figure is sourced from the
    /// equivalent-name man-power setup (EquivalentNameVacancyDistribution) instead of
    /// MotherOrgRankVacancyDistribution. Held / Posting In / Posting Out are identical;
    /// Def/Sur recompute from the new Auth.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ManpowerSummaryResponse>> GetManpowerSummaryByEquivalentName(
        [FromQuery] int? rabCodeId = null)
    {
        var scope = await ResolveRabUnitScopeAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _manpowerSummary.GetManpowerSummaryByEquivalentNameAsync(
            scope.SelectedNodeIds, allowedMemberTypes, rabCodeId, scope.Closure);
        return Ok(result);
    }

    /// <summary>
    /// Returns rank-wise manpower state for each mother organisation, scoped to the current user's
    /// accessible RAB units (both Auth and Held).
    /// Columns: Rank, Auth, Held, Def, Sur, Def %.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<RankWiseManpowerResponse>> GetRankWiseManpower(
        [FromQuery] int? rabCodeId = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _rankWiseManpower.GetRankWiseManpowerAsync(allowedUnits, allowedMemberTypes, rabCodeId);
        return Ok(result);
    }

    /// <summary>
    /// Equivalent-name variant of <see cref="GetRankWiseManpower"/>: rows are EquivalentName
    /// (the equivalent-name man-power setup). Auth comes from EquivalentNameVacancyDistribution;
    /// Held / Posted Out map each employee's rank to its EquivalentName via RankEquivalent.
    /// Columns and response shape are identical (Auth, Held, Def, Sur, Def %).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<RankWiseManpowerResponse>> GetEquivalentNameWiseManpower(
        [FromQuery] int? rabCodeId = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _equivalentNameWiseManpower.GetEquivalentNameWiseManpowerAsync(allowedUnits, allowedMemberTypes, rabCodeId);
        return Ok(result);
    }

    /// <summary>
    /// Returns the list of active mother organisations for the dropdown.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<MotherUnitOrgOption>>> GetMotherOrgOptions()
    {
        var result = await _motherUnitWise.GetMotherOrgOptionsAsync();
        return Ok(result);
    }

    /// <summary>
    /// Returns mother-unit-wise manpower state for a selected mother organisation, scoped to the
    /// current user's accessible RAB units (held only — there's no Auth dimension on this report).
    /// Rows = child units, Columns = ranks, Cells = held count.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<MotherUnitWiseManpowerResponse>> GetMotherUnitWiseManpower(
        [FromQuery] int orgId, [FromQuery] int? rabCodeId = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _motherUnitWise.GetMotherUnitWiseManpowerAsync(orgId, allowedUnits, allowedMemberTypes, rabCodeId);
        return Ok(result);
    }

    /// <summary>
    /// Same as <see cref="GetMotherUnitWiseManpower"/> but columns are EquivalentName (the
    /// equivalent-name man-power setup) instead of MotherOrgRank. Rows and held counts are identical.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<MotherUnitWiseManpowerResponse>> GetMotherUnitWiseManpowerByEquivalentName(
        [FromQuery] int orgId, [FromQuery] int? rabCodeId = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _motherUnitWise.GetMotherUnitWiseManpowerByEquivalentNameAsync(orgId, allowedUnits, allowedMemberTypes, rabCodeId);
        return Ok(result);
    }

    /// <summary>
    /// Returns corps (regiment) wise manpower state for a selected mother organisation, scoped
    /// to the current user's accessible RAB units.
    /// Rows = corps, Columns = ranks, Cells = held count.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<CorpsWiseManpowerResponse>> GetCorpsWiseManpower(
        [FromQuery] int orgId,
        [FromQuery] int? rabCodeId = null,
        [FromQuery] string? mergeMemberTypeIds = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var merge              = ParseIdCsv(mergeMemberTypeIds);
        var result = await _corpsWise.GetCorpsWiseManpowerAsync(orgId, allowedUnits, allowedMemberTypes, rabCodeId, merge);
        return Ok(result);
    }

    /// <summary>
    /// Same as <see cref="GetCorpsWiseManpower"/> but columns are EquivalentName (the equivalent-name
    /// man-power setup) instead of MotherOrgRank. Rows and held counts are identical.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<CorpsWiseManpowerResponse>> GetCorpsWiseManpowerByEquivalentName(
        [FromQuery] int orgId,
        [FromQuery] int? rabCodeId = null,
        [FromQuery] string? mergeMemberTypeIds = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var merge              = ParseIdCsv(mergeMemberTypeIds);
        var result = await _corpsWise.GetCorpsWiseManpowerByEquivalentNameAsync(orgId, allowedUnits, allowedMemberTypes, rabCodeId, merge);
        return Ok(result);
    }

    /// <summary>
    /// Returns corps options for the trade-wise report filter dropdown.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<CorpsOption>>> GetCorpsOptions([FromQuery] int orgId)
    {
        var result = await _tradeWise.GetCorpsOptionsAsync(orgId);
        return Ok(result);
    }

    /// <summary>
    /// Returns trade-wise manpower state for a selected mother organisation, scoped to the
    /// current user's accessible RAB units. Rows = trades, Columns = ranks, Cells = held count.
    /// Optional corps filter.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<TradeWiseManpowerResponse>> GetTradeWiseManpower(
        [FromQuery] int orgId,
        [FromQuery] int? corpsId = null,
        [FromQuery] int? rabCodeId = null,
        [FromQuery] string? mergeMemberTypeIds = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var merge              = ParseIdCsv(mergeMemberTypeIds);
        var result = await _tradeWise.GetTradeWiseManpowerAsync(orgId, corpsId, allowedUnits, allowedMemberTypes, rabCodeId, merge);
        return Ok(result);
    }

    /// <summary>
    /// Same as <see cref="GetTradeWiseManpower"/> but the columns are EquivalentName
    /// (the equivalent-name man-power setup) instead of MotherOrgRank. Rows and held counts
    /// are identical, just grouped by equivalent name via RankEquivalent.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<TradeWiseManpowerResponse>> GetTradeWiseManpowerByEquivalentName(
        [FromQuery] int orgId,
        [FromQuery] int? corpsId = null,
        [FromQuery] int? rabCodeId = null,
        [FromQuery] string? mergeMemberTypeIds = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var merge              = ParseIdCsv(mergeMemberTypeIds);
        var result = await _tradeWise.GetTradeWiseManpowerByEquivalentNameAsync(orgId, corpsId, allowedUnits, allowedMemberTypes, rabCodeId, merge);
        return Ok(result);
    }

    /// <summary>
    /// Returns Organization & Employee-Type (Member-Type) wise manpower state, scoped to the
    /// current user's accessible RAB units. Rows per org = Offr / DAD / OR's (driven by
    /// CommonCode.EmployeeType and the parentCodeId link on basic-setup/mother-org-rank).
    /// Columns: Ser, Rank (member type), Auth, Held, Def, Sur, Posted Out, Rmks.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<MemberTypeWiseManpowerResponse>> GetMemberTypeWiseManpower(
        [FromQuery] int? rabCodeId = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _memberTypeWise.GetMemberTypeWiseManpowerAsync(allowedUnits, allowedMemberTypes, rabCodeId);
        return Ok(result);
    }

    /// <summary>
    /// Same as <see cref="GetMemberTypeWiseManpower"/> but Auth is sourced from the equivalent-name
    /// man-power setup (EquivalentNameVacancyDistribution), rolled up to member type via RankEquivalent.
    /// Held / Posted Out / rows are identical; Def/Sur recompute from the new Auth.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<MemberTypeWiseManpowerResponse>> GetMemberTypeWiseManpowerByEquivalentName(
        [FromQuery] int? rabCodeId = null)
    {
        var allowedUnits       = await ResolveAllowedRabUnitIdsAsync();
        var allowedMemberTypes = await ResolveAllowedMemberTypeIdsAsync();
        var result = await _memberTypeWise.GetMemberTypeWiseManpowerByEquivalentNameAsync(allowedUnits, allowedMemberTypes, rabCodeId);
        return Ok(result);
    }

    /// <summary>
    /// Auth/Held per top-level RAB Unit × RAB Rank (EquivalentName). Rows are CommonCode.RabUnit,
    /// columns are CommonCode.EquivalentName, joined to MotherOrgRank via the RankEquivalent table.
    /// Officer / DAD and the Newly-Posted-Pers columns are dropped from the response by default;
    /// the caller can override with the excludeEquivalentNames query parameter (CSV).
    /// Scoped to the current user's accessible RAB Units when configured.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<UnitRankWiseManpowerResponse>> GetUnitRankWiseManpower(
        [FromQuery] string? excludeEquivalentNames = "Officer,DAD",
        [FromQuery] int? rabUnitId = null,
        [FromQuery] string? mergeMemberTypeIds = null,
        [FromQuery] string? filterMemberTypeIds = null)
    {
        var allowed = await ResolveAllowedRabUnitIdsAsync();
        var skip = (excludeEquivalentNames ?? string.Empty)
            .Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries)
            .ToList();
        var merge = ParseIdCsv(mergeMemberTypeIds);
        var filter = ParseIdCsv(filterMemberTypeIds);
        var result = await _unitRankWise.GetUnitRankWiseManpowerAsync(skip, allowed, rabUnitId, merge, filter);
        return Ok(result);
    }

    /// <summary>
    /// Same as <see cref="GetUnitRankWiseManpower"/> but Auth is sourced from the equivalent-name
    /// man-power setup (EquivalentNameVacancyDistribution). Columns and Held are identical.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<UnitRankWiseManpowerResponse>> GetUnitRankWiseManpowerByEquivalentName(
        [FromQuery] string? excludeEquivalentNames = "Officer,DAD",
        [FromQuery] int? rabUnitId = null,
        [FromQuery] string? mergeMemberTypeIds = null,
        [FromQuery] string? filterMemberTypeIds = null)
    {
        var allowed = await ResolveAllowedRabUnitIdsAsync();
        var skip = (excludeEquivalentNames ?? string.Empty)
            .Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries)
            .ToList();
        var merge = ParseIdCsv(mergeMemberTypeIds);
        var filter = ParseIdCsv(filterMemberTypeIds);
        var result = await _unitRankWise.GetUnitRankWiseManpowerByEquivalentNameAsync(skip, allowed, rabUnitId, merge, filter);
        return Ok(result);
    }

    /// <summary>Parses a comma-separated CodeId list into distinct positive ids.</summary>
    private static List<int> ParseIdCsv(string? csv) =>
        (csv ?? string.Empty)
            .Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries)
            .Select(s => int.TryParse(s, out var n) ? n : 0)
            .Where(n => n > 0)
            .Distinct()
            .ToList();

    /// <summary>
    /// Serving-manpower count per RAB Unit × Trade (NOT grouped by mother org). Rows are top-level
    /// CommonCode.RabUnit; pass rabUnitId to drill into that unit's Wings. Trade columns are merged
    /// by name so the same trade under different mother orgs collapses into one column.
    /// Scoped to the current user's accessible RAB Units when configured.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<UnitTradeWiseManpowerResponse>> GetUnitTradeWiseManpower(
        [FromQuery] int? rabUnitId = null)
    {
        var allowed = await ResolveAllowedRabUnitIdsAsync();
        var result = await _unitTradeWise.GetUnitTradeWiseManpowerAsync(allowed, rabUnitId);
        return Ok(result);
    }

    /// <summary>
    /// Serving-manpower count per RAB Unit × Special Qualification. Rows are top-level
    /// CommonCode.RabUnit; pass rabUnitId to drill into that unit's Wings. Columns are active
    /// SpecialQualification codes from basic setup (same as serving-member-entry). A member with
    /// multiple qualifications is counted in each matching column; row Total is distinct members.
    /// Scoped to the current user's accessible RAB Units when configured.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<UnitSpecialQualificationWiseManpowerResponse>> GetUnitSpecialQualificationWiseManpower(
        [FromQuery] int? rabUnitId = null)
    {
        var allowed = await ResolveAllowedRabUnitIdsAsync();
        var result = await _unitSpecialQualWise.GetUnitSpecialQualificationWiseManpowerAsync(allowed, rabUnitId);
        return Ok(result);
    }

    /// <summary>
    /// Returns unit-wise serving manpower counts for bar chart, scoped to the current user's
    /// accessible RAB units. Optional combinable multi-value filters (repeat the query key per
    /// value): orgIds (basic-setup/mother-org), memberTypeIds, rankIds (basic-setup/mother-org-rank
    /// CodeId), tradeIds (CommonCode Trade CodeId). Values within one filter are OR-ed.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<UnitWiseBarChartResponse>> GetUnitWiseBarChart(
        [FromQuery] List<int>? orgIds        = null,
        [FromQuery] List<int>? memberTypeIds = null,
        [FromQuery] List<int>? rankIds       = null,
        [FromQuery] List<int>? tradeIds      = null)
    {
        var allowed = await ResolveAllowedRabUnitIdsAsync();
        var result = await _unitWiseBarChart.GetUnitWiseBarChartAsync(orgIds, memberTypeIds, rankIds, tradeIds, allowed);
        return Ok(result);
    }
}
