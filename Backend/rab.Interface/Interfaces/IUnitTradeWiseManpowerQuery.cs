using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IUnitTradeWiseManpowerQuery
{
    /// <summary>
    /// Serving-manpower count per RAB Unit × Trade (NOT grouped by mother org).
    /// Rows: top-level CommonCode.RabUnit by default; CommonCode.RabWing children when
    /// <paramref name="rabUnitId"/> is set (drill-down). Columns: Trade, merged by name — every
    /// CommonCode.Trade sharing the same (case-insensitive) English name collapses into one column.
    /// <paramref name="allowedRabUnitIds"/>: non-null restricts visible rows / counts to that scope.
    /// </summary>
    Task<UnitTradeWiseManpowerResponse> GetUnitTradeWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        CancellationToken ct = default);
}
