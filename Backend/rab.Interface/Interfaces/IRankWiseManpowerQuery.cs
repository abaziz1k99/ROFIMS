using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IRankWiseManpowerQuery
{
    /// <summary>
    /// Returns rank-wise manpower per mother organisation.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts both Auth (via vacancy distribution
    /// to RABCodeIds inside the unit subtree) and Held (via currently-active PreviousRABServiceInfo)
    /// to those units; null = unrestricted.
    /// <paramref name="allowedMemberTypeIds"/>: non-null narrows ranks (via MotherOrgRank.ParentCodeId),
    /// Auth (via MotherOrgRankVacancyDistribution.MotherOrgRankId) and Held / PostingOut
    /// (via EmployeeInfo.MemberType). null = unrestricted.
    /// </summary>
    Task<RankWiseManpowerResponse> GetRankWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        List<int>? allowedMemberTypeIds,
        int? filterRabCodeId = null,
        CancellationToken ct = default);
}
