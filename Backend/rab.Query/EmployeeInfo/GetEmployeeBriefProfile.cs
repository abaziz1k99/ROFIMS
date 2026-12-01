using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

public record GetEmployeeBriefProfile(int EmployeeID) : IRequest<EmployeeBriefProfile?>;
