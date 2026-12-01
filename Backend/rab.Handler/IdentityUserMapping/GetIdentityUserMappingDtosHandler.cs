using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserMapping;
using ViewModels;

namespace Handler.IdentityUserMapping
{
    public class GetIdentityUserMappingDtosHandler : IRequestHandler<GetIdentityUserMappingDtos, List<IdentityUserMappingDto>>
    {
        private readonly IIdentityUserMappingQuery _query;

        public GetIdentityUserMappingDtosHandler(IIdentityUserMappingQuery query)
        {
            _query = query;
        }

        public async Task<List<IdentityUserMappingDto>> Handle(GetIdentityUserMappingDtos request, CancellationToken cancellationToken)
        {
            return await _query.GetMappingDtosAsync();
        }
    }
}
