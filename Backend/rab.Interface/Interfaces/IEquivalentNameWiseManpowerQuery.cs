using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IEquivalentNameWiseManpowerQuery
{
    /// <summary>
    /// Same shape as the rank-wise manpower report, but the rank axis is
    /// EquivalentName (the equivalent-name man-power setup). Auth is sourced from
    /// EquivalentNameVacancyDistribution; Held / Posted Out are mapped from each
    /// employee's MotherOrgRank to its EquivalentName via the RankEquivalent table.
    /// Reuses <see cref="RankWiseManpowerResponse"/> (RankId/RankName carry the
    /// EquivalentName id/name).
    /// </summary>
    Task<RankWiseManpowerResponse> GetEquivalentNameWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default);
}
