using MediatR;
using ViewModels;

namespace Queries.ExBdLeaveApplication
{
    /// <summary>
    /// Checks whether an employee is eligible to apply for Ex-BD leave.
    /// FromDate/ToDate are optional — when null, only checks serving status.
    /// ExcludeApplicationId (edit mode) leaves that application out of the overlap check and
    /// skips the serving-status check.
    /// Returns ResultViewModel: StatusCode 200 = eligible, 400 = not eligible.
    /// </summary>
    public record CheckExBdLeaveEligibility(
        int EmployeeId,
        DateOnly? FromDate,
        DateOnly? ToDate,
        int? ExcludeApplicationId = null
    ) : IRequest<ResultViewModel>;
}
