using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface ITradeWiseManpowerQuery
{
    Task<List<CorpsOption>> GetCorpsOptionsAsync(int orgId, CancellationToken ct = default);

    /// <summary>
    /// Returns the trade × rank pivot for the selected mother org (optionally filtered by corps).
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts held counts to employees whose
    /// currently-active RAB posting is in those units; null = unrestricted.
    /// <paramref name="allowedMemberTypeIds"/>: non-null narrows the rank columns (via
    /// MotherOrgRank.ParentCodeId) and Held counts (via EmployeeInfo.MemberType); null = unrestricted.
    /// <paramref name="mergeMemberTypeIds"/>: for each EmployeeType id listed, every rank that hangs
    /// off it (via MotherOrgRank.ParentCodeId) collapses into one column named after that
    /// EmployeeType, and the individual rank columns under it are hidden. Empty/null = no merging.
    /// Mirrors the merge semantics of <see cref="ICorpsWiseManpowerQuery"/>.
    /// </summary>
    Task<TradeWiseManpowerResponse> GetTradeWiseManpowerAsync(
        int orgId,
        int? corpsId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? mergeMemberTypeIds = null,
        CancellationToken ct = default);

    /// <summary>
    /// Same report, but the columns are EquivalentName (the equivalent-name man-power setup)
    /// instead of MotherOrgRank: each serving member's rank is remapped to its EquivalentName
    /// via RankEquivalent and counted under that column. Rows (trades) are unchanged.
    /// RankId/RankName on the response carry the EquivalentName id/name.
    /// </summary>
    Task<TradeWiseManpowerResponse> GetTradeWiseManpowerByEquivalentNameAsync(
        int orgId,
        int? corpsId,
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        List<int>? mergeMemberTypeIds = null,
        CancellationToken ct = default);
}
