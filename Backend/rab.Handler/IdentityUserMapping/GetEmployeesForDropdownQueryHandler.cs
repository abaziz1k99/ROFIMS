using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.IdentityUserMapping;
using ViewModels;

namespace Handler.IdentityUserMapping
{
    public class GetEmployeesForDropdownQueryHandler : IRequestHandler<GetEmployeesForDropdownQuery, List<EmployeeDropdownDto>>
    {
        private readonly IIdentityUserMappingQuery _query;

        public GetEmployeesForDropdownQueryHandler(IIdentityUserMappingQuery query)
        {
            _query = query;
        }

        public async Task<List<EmployeeDropdownDto>> Handle(GetEmployeesForDropdownQuery request, CancellationToken cancellationToken)
        {
            return await _query.GetEmployeesForDropdownAsync(request.Search);
        }
    }
}
