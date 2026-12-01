using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserMemberTypeAccess;

namespace Handler.IdentityUserMemberTypeAccess
{
    public class GetMemberTypeIdsByUserIdHandler : IRequestHandler<GetMemberTypeIdsByUserId, List<int>>
    {
        private readonly IIdentityUserMemberTypeAccessQuery _query;

        public GetMemberTypeIdsByUserIdHandler(IIdentityUserMemberTypeAccessQuery query)
        {
            _query = query;
        }

        public async Task<List<int>> Handle(GetMemberTypeIdsByUserId request, CancellationToken cancellationToken)
        {
            return await _query.GetMemberTypeIdsByUserIdAsync(request.UserId);
        }
    }
}
