using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IUnitRankWiseManpowerQuery
{
    /// <summary>
    /// Auth/Held aggregated per row × column.
    /// Rows: top-level CommonCode.RabUnit by default; CommonCode.RabWing children when
    /// <paramref name="rabUnitId"/> is set.
    /// Columns: by default every rank is shown as its own CommonCode.EquivalentName column
    /// (joined via RankEquivalent → MotherOrgRank). For each EmployeeType id in
    /// <paramref name="mergeMemberTypeIds"/>, every rank that hangs off that member type (via
    /// MotherOrgRank.ParentCodeId) collapses into one merged column for that EmployeeType and
    /// the individual rank columns under it are hidden.
    /// <paramref name="excludeEquivalentNamesEN"/>: case-insensitive English names of
    /// EquivalentName columns to skip. Does not affect merged member-type columns.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts visible rows and Auth/Held to
    /// that scope; null = no RAB-Unit-scope filter.
    /// <paramref name="filterMemberTypeIds"/>: non-empty restricts the COLUMNS to ranks that hang
    /// off one of those EmployeeType ids (via MotherOrgRank.ParentCodeId); empty = every rank.
    /// </summary>
    Task<UnitRankWiseManpowerResponse> GetUnitRankWiseManpowerAsync(
        List<string> excludeEquivalentNamesEN,
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        List<int> mergeMemberTypeIds,
        List<int> filterMemberTypeIds,
        CancellationToken ct = default);

    /// <summary>
    /// Same report, but Auth is sourced from the equivalent-name man-power setup
    /// (EquivalentNameVacancyDistribution, keyed by EquivalentNameId) instead of
    /// MotherOrgRankVacancyDistribution. Columns and Held are computed identically.
    /// </summary>
    Task<UnitRankWiseManpowerResponse> GetUnitRankWiseManpowerByEquivalentNameAsync(
        List<string> excludeEquivalentNamesEN,
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        List<int> mergeMemberTypeIds,
        List<int> filterMemberTypeIds,
        CancellationToken ct = default);
}
