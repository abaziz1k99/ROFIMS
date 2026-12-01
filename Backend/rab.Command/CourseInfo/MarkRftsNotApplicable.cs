using MediatR;
using ViewModels;

namespace Commands.CourseInfo;

/// <summary>
/// Marks an employee as exempt from RAB Orientation Training (RFTS) — sets
/// EmployeeInfo.IsRFTSComplted to NotApplicable with the reason in RftsRemark.
/// Once set, the member stops appearing in the pending-RFTS pickers.
/// </summary>
public record MarkRftsNotApplicableRequest(
    int EmployeeId,
    string Remark
) : IRequest<ResultViewModel>
{
    /// <summary>JWT-derived identity user id; controller sets this for the audit columns.</summary>
    public string CurrentUserId { get; init; }
}
