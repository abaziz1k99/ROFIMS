using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IMotherUnitWiseManpowerQuery
{
    Task<List<MotherUnitOrgOption>> GetMotherOrgOptionsAsync(CancellationToken ct = default);

    /// <summary>
    /// Returns the mother-unit pivot (units × ranks) for the selected mother organisation.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts the held counts to employees whose
    /// currently-active RAB posting is in one of these units; null = unrestricted.
    /// <paramref name="allowedMemberTypeIds"/>: non-null narrows the rank columns (via
    /// MotherOrgRank.ParentCodeId) and Held counts (via EmployeeInfo.MemberType); null = unrestricted.
    /// </summary>
    Task<MotherUnitWiseManpowerResponse> GetMotherUnitWiseManpowerAsync(
        int orgId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Same report, but columns are EquivalentName (the equivalent-name man-power setup) instead
    /// of MotherOrgRank: each serving member's rank is remapped to its EquivalentName via
    /// RankEquivalent. Rows (child units) and held counts are unchanged.
    /// </summary>
    Task<MotherUnitWiseManpowerResponse> GetMotherUnitWiseManpowerByEquivalentNameAsync(
        int orgId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default);
}
