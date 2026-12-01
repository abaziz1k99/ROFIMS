using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserRabUnitAccess;
using ViewModels;

namespace Handler.IdentityUserRabUnitAccess
{
    public class GetUserRabUnitAccessesHandler : IRequestHandler<GetUserRabUnitAccesses, List<UserRabUnitAccessDto>>
    {
        private readonly IIdentityUserRabUnitAccessQuery _query;

        public GetUserRabUnitAccessesHandler(IIdentityUserRabUnitAccessQuery query)
        {
            _query = query;
        }

        public async Task<List<UserRabUnitAccessDto>> Handle(GetUserRabUnitAccesses request, CancellationToken cancellationToken)
        {
            return await _query.GetAllByUserAsync();
        }
    }
}
