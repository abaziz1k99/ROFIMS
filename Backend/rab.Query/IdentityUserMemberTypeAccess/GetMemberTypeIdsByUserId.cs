using System.Collections.Generic;
using MediatR;

namespace Queries.IdentityUserMemberTypeAccess
{
    /// <summary>Returns the list of MemberType (CommonCode.CodeId) IDs a user has access to.</summary>
    public record GetMemberTypeIdsByUserId(string UserId) : IRequest<List<int>>;
}
