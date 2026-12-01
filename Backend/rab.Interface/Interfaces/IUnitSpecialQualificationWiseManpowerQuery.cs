using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ViewModels;

namespace Interfaces;

public interface IUnitSpecialQualificationWiseManpowerQuery
{
    /// <summary>
    /// Serving-manpower count per RAB Unit × Special Qualification. Rows: top-level CommonCode.RabUnit
    /// by default; CommonCode.RabWing children when <paramref name="rabUnitId"/> is set (drill-down).
    /// Columns: active CommonCode.SpecialQualification entries. A member with multiple qualifications
    /// is counted once per matching column; row Total is distinct members with at least one qualification.
    /// </summary>
    Task<UnitSpecialQualificationWiseManpowerResponse> GetUnitSpecialQualificationWiseManpowerAsync(
        List<int>? allowedRabUnitIds,
        int? rabUnitId,
        CancellationToken ct = default);
}
