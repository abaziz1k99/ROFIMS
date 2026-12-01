using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IMemberTypeWiseManpowerQuery
{
    /// <summary>
    /// Returns member-type-wise (Offr / DAD / OR's …) manpower per mother organisation.
    /// Member types come from CommonCode (CodeType = "EmployeeType") and are linked from each
    /// MotherOrgRank row via ParentCodeId (basic-setup/mother-org-rank).
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts both Auth (via
    /// MotherOrgRankVacancyDistribution.RABCodeId inside the unit subtree — basic-setup/
    /// vacancy-distribution-summary) and Held (via currently-active PreviousRABServiceInfo)
    /// to those units; null = unrestricted.
    /// <paramref name="allowedMemberTypeIds"/>: non-null filters the visible member-type
    /// rows AND narrows Auth (via MotherOrgRank.ParentCodeId) / Held / PostingOut
    /// (via EmployeeInfo.MemberType); null = unrestricted.
    /// </summary>
    Task<MemberTypeWiseManpowerResponse> GetMemberTypeWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Same report, but Auth is sourced from the equivalent-name man-power setup
    /// (EquivalentNameVacancyDistribution) and rolled up to member type via
    /// RankEquivalent → MotherOrgRank.ParentCodeId. Held / Posted Out / rows are identical;
    /// Def/Sur recompute from the new Auth.
    /// </summary>
    Task<MemberTypeWiseManpowerResponse> GetMemberTypeWiseManpowerByEquivalentNameAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default);
}
