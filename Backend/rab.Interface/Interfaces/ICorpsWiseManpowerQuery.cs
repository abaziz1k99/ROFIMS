using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface ICorpsWiseManpowerQuery
{
    /// <summary>
    /// Returns the corps × rank pivot for the selected mother org.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts held counts to employees whose
    /// currently-active RAB posting is in those units; null = unrestricted.
    /// <paramref name="allowedMemberTypeIds"/>: non-null narrows the rank columns (via
    /// MotherOrgRank.ParentCodeId) and Held counts (via EmployeeInfo.MemberType); null = unrestricted.
    /// <paramref name="mergeMemberTypeIds"/>: for each EmployeeType id listed, every rank that hangs
    /// off it (via MotherOrgRank.ParentCodeId) collapses into one column named after that
    /// EmployeeType, and the individual rank columns under it are hidden. Empty/null = no merging.
    /// Mirrors the merge semantics of <see cref="IUnitRankWiseManpowerQuery"/>.
    /// </summary>
    Task<CorpsWiseManpowerResponse> GetCorpsWiseManpowerAsync(
        int orgId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? mergeMemberTypeIds = null,
        CancellationToken ct = default);

    /// <summary>
    /// Same report, but columns are EquivalentName (the equivalent-name man-power setup) instead
    /// of MotherOrgRank: each serving member's rank is remapped to its EquivalentName via
    /// RankEquivalent. Rows (corps) and held counts are unchanged.
    /// </summary>
    Task<CorpsWiseManpowerResponse> GetCorpsWiseManpowerByEquivalentNameAsync(
        int orgId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? mergeMemberTypeIds = null,
        CancellationToken ct = default);
}
