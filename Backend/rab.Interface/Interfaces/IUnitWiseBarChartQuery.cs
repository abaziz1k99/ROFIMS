using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IUnitWiseBarChartQuery
{
    /// <summary>
    /// Returns one bar per RAB Unit with serving-member counts (rolled up through Wing/Branch/...).
    /// <paramref name="orgIds"/> (mother organisation, basic-setup/mother-org),
    /// <paramref name="memberTypeIds"/>, <paramref name="rankIds"/> (basic-setup/mother-org-rank),
    /// and <paramref name="tradeIds"/> are optional combinable multi-value filters applied to the
    /// counted serving members (null/empty = no filter; values within one filter are OR-ed).
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts both the bars
    /// shown and the counts to only those units; null = unrestricted.
    /// </summary>
    Task<UnitWiseBarChartResponse> GetUnitWiseBarChartAsync(
        List<int>? orgIds,
        List<int>? memberTypeIds,
        List<int>? rankIds,
        List<int>? tradeIds,
        List<int>? allowedRabUnitIds,
        CancellationToken ct = default);
}
