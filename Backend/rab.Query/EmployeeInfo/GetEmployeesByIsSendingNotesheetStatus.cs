using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

public record GetEmployeesByIsSendingNotesheetStatusRequest(string Status) : IRequest<List<EmployeeList>>;
