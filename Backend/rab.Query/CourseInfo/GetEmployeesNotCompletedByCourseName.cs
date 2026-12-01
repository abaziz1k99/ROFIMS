using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.CourseInfo;

public record GetEmployeesNotCompletedByCourseName(int CourseNameId, EmployeeCourseFilterRequest Filter = null)
    : IRequest<List<EmployeeSearchInfo>>
{
    /// <summary>JWT-derived identity user id; controller sets this. When set, the
    /// handler restricts the result list to employees whose MemberType is in the
    /// caller's allowed-member-type set (no org-tree scope on this endpoint).</summary>
    public string? CurrentUserId { get; init; }
}
