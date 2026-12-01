using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserRabUnitAccess;

namespace Handler.IdentityUserRabUnitAccess
{
    public class GetRabUnitIdsByUserIdHandler : IRequestHandler<GetRabUnitIdsByUserId, List<int>>
    {
        private readonly IIdentityUserRabUnitAccessQuery _query;

        public GetRabUnitIdsByUserIdHandler(IIdentityUserRabUnitAccessQuery query)
        {
            _query = query;
        }

        public async Task<List<int>> Handle(GetRabUnitIdsByUserId request, CancellationToken cancellationToken)
        {
            return await _query.GetRabUnitIdsByUserIdAsync(request.UserId);
        }
    }
}
