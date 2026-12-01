using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Commands.IdentityUserRabUnitAccess
{
    /// <summary>
    /// Replace-all command: deletes existing RAB Unit access rows for the user and inserts the provided set.
    /// An empty list is valid and clears all of the user's RAB Unit access.
    /// </summary>
    public record SetIdentityUserRabUnitAccesses(
        string IdentityUserId,
        IReadOnlyList<int> RabUnitIds,
        string InsertBy,
        string UpdateBy) : IRequest<ResultViewModel>;
}
