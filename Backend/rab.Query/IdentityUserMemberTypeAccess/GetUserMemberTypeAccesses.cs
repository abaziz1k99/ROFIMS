using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.IdentityUserMemberTypeAccess
{
    /// <summary>Returns one row per identity user with their assigned member-type IDs and names.</summary>
    public record GetUserMemberTypeAccesses() : IRequest<List<UserMemberTypeAccessDto>>;
}
