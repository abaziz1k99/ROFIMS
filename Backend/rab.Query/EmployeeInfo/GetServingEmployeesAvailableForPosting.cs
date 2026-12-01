using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

public record GetServingEmployeesAvailableForPostingRequest() : IRequest<List<EmployeeList>>;
