using Interfaces;
using MediatR;
using Queries.CourseInfo;
using rab.Models;

namespace Handler.CourseInfo;

public class GetEmployeesPendingRftsHandler : IRequestHandler<GetEmployeesPendingRfts, List<EmployeeSearchInfo>>
{
    private readonly IEmployeesNotCompletedByCourseQuery _query;
    private readonly IIdentityUserMemberTypeAccessQuery _memberTypeAccessQuery;

    public GetEmployeesPendingRftsHandler(
        IEmployeesNotCompletedByCourseQuery query,
        IIdentityUserMemberTypeAccessQuery memberTypeAccessQuery)
    {
        _query = query;
        _memberTypeAccessQuery = memberTypeAccessQuery;
    }

    public async Task<List<EmployeeSearchInfo>> Handle(GetEmployeesPendingRfts request, CancellationToken cancellationToken)
    {
        // Same member-type access model as the autocomplete path: fail-OPEN — a user
        // with no IdentityUserMemberTypeAccess rows is unrestricted; a user with some
        // rows is filtered to those member types only.
        List<int>? allowedMemberTypeIds = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
        {
            var ids = await _memberTypeAccessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
            if (ids.Count > 0)
                allowedMemberTypeIds = ids;
        }

        return await _query.GetEmployeesPendingRftsAsync(request.Filter, allowedMemberTypeIds, cancellationToken);
    }
}
