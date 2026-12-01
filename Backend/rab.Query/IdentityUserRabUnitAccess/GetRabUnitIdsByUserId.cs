using System.Collections.Generic;
using MediatR;

namespace Queries.IdentityUserRabUnitAccess
{
    /// <summary>Returns the list of RAB Unit (CommonCode.CodeId) IDs a user has access to.</summary>
    public record GetRabUnitIdsByUserId(string UserId) : IRequest<List<int>>;
}
