using MediatR;
using System.Collections.Generic;
using ViewModels;

namespace Queries.IdentityUserMapping
{
    /// <summary>
    /// Returns mapping rows with employee display info. Controller merges with identity users for Email/UserName.
    /// </summary>
    public record GetIdentityUserMappingDtos() : IRequest<List<IdentityUserMappingDto>>;
}
