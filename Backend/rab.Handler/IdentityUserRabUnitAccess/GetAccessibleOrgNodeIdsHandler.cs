using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserRabUnitAccess;

namespace Handler.IdentityUserRabUnitAccess
{
    public class GetAccessibleOrgNodeIdsHandler : IRequestHandler<GetAccessibleOrgNodeIds, List<int>>
    {
        private readonly IIdentityUserRabUnitAccessQuery _query;

        public GetAccessibleOrgNodeIdsHandler(IIdentityUserRabUnitAccessQuery query)
        {
            _query = query;
        }

        public async Task<List<int>> Handle(GetAccessibleOrgNodeIds request, CancellationToken cancellationToken)
        {
            return await _query.GetAccessibleOrgNodeIdsAsync(request.UserId);
        }
    }
}
