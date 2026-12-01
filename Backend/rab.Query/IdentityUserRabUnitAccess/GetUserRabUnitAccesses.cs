using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.IdentityUserRabUnitAccess
{
    /// <summary>Returns one row per identity user with their assigned RAB Unit IDs and names.</summary>
    public record GetUserRabUnitAccesses() : IRequest<List<UserRabUnitAccessDto>>;
}
