using rab.Models;
using ViewModels;

namespace Interfaces;

public interface IEmployeesNotCompletedByCourseQuery
{
    /// <summary>
    /// Returns employees not enrolled in the course. When <paramref name="allowedMemberTypeIds"/>
    /// is non-null and non-empty, the result is further restricted to employees whose
    /// <c>MemberTypeId</c> is in the set — driven by /emp-send-to-course's
    /// "access control on member type" requirement.
    /// </summary>
    Task<List<EmployeeSearchInfo>> GetEmployeesNotCompletedByCourseNameAsync(
        int courseNameId,
        EmployeeCourseFilterRequest filter = null,
        List<int>? allowedMemberTypeIds = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all employees pending RFTS — those whose <c>EmployeeInfo.IsRFTSComplted</c>
    /// is NULL or false — for the /emp-send-to-course table view. Ex-members are
    /// always excluded. Optional <paramref name="filter"/> fields (OrgId, MemberTypeId,
    /// RankId, TradeId, JoiningDateFrom/To, Query) narrow the result; when
    /// <paramref name="allowedMemberTypeIds"/> is non-null/non-empty the list is further
    /// restricted to those member types. Unlike the autocomplete path, an empty
    /// <c>Query</c> does NOT short-circuit — the full pending list is returned (capped
    /// by <c>filter.Take</c> when supplied).
    /// </summary>
    Task<List<EmployeeSearchInfo>> GetEmployeesPendingRftsAsync(
        EmployeeCourseFilterRequest filter = null,
        List<int>? allowedMemberTypeIds = null,
        CancellationToken cancellationToken = default);
}
