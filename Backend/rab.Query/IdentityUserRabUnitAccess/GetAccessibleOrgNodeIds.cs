using System.Collections.Generic;
using MediatR;

namespace Queries.IdentityUserRabUnitAccess
{
    /// <summary>
    /// Returns the descendant CLOSURE of a user's selected org-nodes — every
    /// CommonCode.CodeId at any level (Unit / Wing / Branch / Sub-Branch /
    /// Section / Sub-Section) the user is allowed to see. Backed by a recursive
    /// CTE on CommonCode(ParentCodeId). Use this for data scoping. Use
    /// <see cref="GetRabUnitIdsByUserId"/> for the edit-form pre-fill (selected
    /// nodes only, without descendant expansion).
    /// </summary>
    public record GetAccessibleOrgNodeIds(string UserId) : IRequest<List<int>>;
}
