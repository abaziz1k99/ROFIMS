using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserMemberTypeAccess;
using ViewModels;

namespace Handler.IdentityUserMemberTypeAccess
{
    public class GetUserMemberTypeAccessesHandler : IRequestHandler<GetUserMemberTypeAccesses, List<UserMemberTypeAccessDto>>
    {
        private readonly IIdentityUserMemberTypeAccessQuery _query;

        public GetUserMemberTypeAccessesHandler(IIdentityUserMemberTypeAccessQuery query)
        {
            _query = query;
        }

        public async Task<List<UserMemberTypeAccessDto>> Handle(GetUserMemberTypeAccesses request, CancellationToken cancellationToken)
        {
            return await _query.GetAllByUserAsync();
        }
    }
}
