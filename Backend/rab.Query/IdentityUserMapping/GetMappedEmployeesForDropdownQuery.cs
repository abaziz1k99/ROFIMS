using MediatR;
using System.Collections.Generic;
using ViewModels;

namespace Queries.IdentityUserMapping
{
    public record GetMappedEmployeesForDropdownQuery(string Search = null) : IRequest<List<ApprovalPersonDropdownDto>>;
}
