using Interfaces;
using MediatR;
using Queries.CourseInfo;
using rab.Models;

namespace Handler.CourseInfo;

public class GetEmployeesNotCompletedByCourseNameHandler : IRequestHandler<GetEmployeesNotCompletedByCourseName, List<EmployeeSearchInfo>>
{
    private readonly IEmployeesNotCompletedByCourseQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetEmployeesNotCompletedByCourseNameHandler(
        IEmployeesNotCompletedByCourseQuery query,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<List<EmployeeSearchInfo>> Handle(GetEmployeesNotCompletedByCourseName request, CancellationToken cancellationToken)
    {
        // Resolve the caller's member-type allowlist. No org-tree scope on this
        // endpoint — the requirement is "access control only on member type".
        // Fail-OPEN: a user with no IdentityUserMemberTypeAccess rows is treated
        // as unrestricted (admin behaviour) and sees every member type. A user
        // with some rows is filtered to those types only.
        List<int>? allowedMemberTypeIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            var ids = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            if (ids.Count > 0)
                allowedMemberTypeIds = ids;
        }

        return await _query.GetEmployeesNotCompletedByCourseNameAsync(
            request.CourseNameId, request.Filter, allowedMemberTypeIds, cancellationToken);
    }
}
