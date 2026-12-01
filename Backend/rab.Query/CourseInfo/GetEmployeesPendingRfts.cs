using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.CourseInfo;

/// <summary>
/// Lists employees pending RFTS (EmployeeInfo.IsRFTSComplted NULL or false).
/// Optional <see cref="Filter"/> narrows by org / member type / rank / trade /
/// joining-date range / free-text.
///
/// Two callers with different scopes:
///  - /emp-rfts-course-ref sets no gate — it needs every pending employee in
///    order to build a course's member selection.
///  - /emp-send-to-course sets Filter.OnlyCourseRefMembers, so it sees only
///    those already selected onto an RFTS Course / Reference.
/// </summary>
public record GetEmployeesPendingRfts(EmployeeCourseFilterRequest Filter = null)
    : IRequest<List<EmployeeSearchInfo>>
{
    /// <summary>JWT-derived identity user id; controller sets this. When set, the handler
    /// restricts the result to employees whose MemberType is in the caller's allowed set.</summary>
    public string? CurrentUserId { get; init; }
}
