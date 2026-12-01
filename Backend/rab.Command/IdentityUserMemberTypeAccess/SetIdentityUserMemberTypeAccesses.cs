using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.IdentityUserMemberTypeAccess
{
    /// <summary>
    /// Replace-all command: deletes existing access rows for the user and inserts the provided set.
    /// An empty list is valid and clears all of the user's member-type access.
    /// </summary>
    public record SetIdentityUserMemberTypeAccesses(
        string IdentityUserId,
        IReadOnlyList<int> MemberTypeIds,
        string InsertBy,
        string UpdateBy) : IRequest<ResultViewModel>;
}
