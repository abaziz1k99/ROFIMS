using System.Collections.Generic;
using MediatR;

namespace Queries.CommonCode
{
    /// <summary>
    /// Returns active EmployeeType CommonCode rows restricted to the given user's allowed MemberTypeIds.
    /// Empty allowed list → empty result (fail-closed).
    /// </summary>
    public record GetAccessibleMemberTypesForCurrentUser(string UserId) : IRequest<List<rab.Models.CommonCode>>;
}
