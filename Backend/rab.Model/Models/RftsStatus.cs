namespace rab.Models;

/// <summary>
/// RAB Orientation Training (RFTS) status for an employee — stored in
/// <c>EmployeeInfo.IsRFTSComplted</c> as an INT.
/// </summary>
/// <remarks>
/// The column began as a BIT and was widened to INT when the third answer was
/// added (see <c>rab.Data/Sql/EmployeeInfo_Widen_IsRFTSComplted.sql</c>), so the
/// numeric values of <see cref="No"/> and <see cref="Yes"/> are fixed by the
/// existing data and must not be renumbered.
///
/// A NULL column means "never set" — legacy rows written before the field
/// existed. Everything that reads this treats NULL the same as <see cref="No"/>:
/// the member still owes the training. Only <see cref="NotApplicable"/> takes
/// someone out of the pipeline for good.
/// </remarks>
public enum RftsStatus
{
    No = 0,
    Yes = 1,
    NotApplicable = 2
}
