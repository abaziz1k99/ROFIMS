using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IManpowerSummaryQuery
{
    /// <summary>
    /// Returns manpower summary aggregated by mother organisation.
    /// <para>
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts the Held count
    /// (and therefore Def/Sur) to employees whose currently-active RAB unit is
    /// in this set. null = no RAB-Unit-scope filter (full access).
    /// </para>
    /// <para>
    /// <paramref name="allowedMemberTypeIds"/>: non-null narrows every figure
    /// (Auth via MotherOrgRank.ParentCodeId, Held / PostingOut via
    /// EmployeeInfo.MemberType, PostingIn via PermanentPostingJoineeDetail.MemberType)
    /// to those member types. null = no member-type filter. Empty list also
    /// represents unrestricted (caller should pass null in that case, but the
    /// query treats empty defensively as unrestricted to match other endpoints).
    /// </para>
    /// <para>
    /// <paramref name="filterRabCodeId"/>: optional user-chosen org-tree node
    /// (Unit / Wing / Branch / Sub-Branch / Section / Sub-Section). When set, the
    /// whole report (Auth + Held + Def/Sur) is scoped to that node's subtree,
    /// intersected with the user's access closure. null = no node filter.
    /// </para>
    /// </summary>
    Task<ManpowerSummaryResponse> GetManpowerSummaryAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? allowedRabCodeClosure = null,
        CancellationToken ct = default);

    /// <summary>
    /// Same report as <see cref="GetManpowerSummaryAsync"/>, but the Auth figure
    /// is sourced from <c>EquivalentNameVacancyDistribution</c> (the equivalent-name
    /// man-power setup) instead of <c>MotherOrgRankVacancyDistribution</c>. Held,
    /// Posting In and Posting Out are computed identically; Def/Sur recompute from
    /// the new Auth. Auth is NOT member-type filtered here because EquivalentName
    /// codes carry no rank→member-type linkage (RAB-unit / node scope still applies).
    /// </summary>
    Task<ManpowerSummaryResponse> GetManpowerSummaryByEquivalentNameAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? allowedRabCodeClosure = null,
        CancellationToken ct = default);
}
