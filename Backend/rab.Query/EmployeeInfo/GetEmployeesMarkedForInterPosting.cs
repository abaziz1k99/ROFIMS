using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

public record GetEmployeesMarkedForInterPostingRequest() : IRequest<List<EmployeeList>>;
