using MediatR;
using System.Collections.Generic;
using ViewModels;

namespace Queries.IdentityUserMapping
{
    public record GetEmployeesForDropdownQuery(string Search = null) : IRequest<List<EmployeeDropdownDto>>;
}
