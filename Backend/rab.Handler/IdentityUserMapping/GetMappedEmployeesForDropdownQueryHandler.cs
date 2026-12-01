using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserMapping;
using ViewModels;

namespace Handler.IdentityUserMapping
{
    public class GetMappedEmployeesForDropdownQueryHandler : IRequestHandler<GetMappedEmployeesForDropdownQuery, List<ApprovalPersonDropdownDto>>
    {
        private readonly IIdentityUserMappingQuery _query;

        public GetMappedEmployeesForDropdownQueryHandler(IIdentityUserMappingQuery query)
        {
            _query = query;
        }

        public async Task<List<ApprovalPersonDropdownDto>> Handle(GetMappedEmployeesForDropdownQuery request, CancellationToken cancellationToken)
        {
            return await _query.GetMappedEmployeesForDropdownAsync(request.Search);
        }
    }
}
