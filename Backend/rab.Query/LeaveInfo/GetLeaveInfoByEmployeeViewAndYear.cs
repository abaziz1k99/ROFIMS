using MediatR;
using rab.Models;

namespace Queries.LeaveInfo;

public record GetLeaveInfoByEmployeeViewAndYear(int EmployeeId, int Year) : IRequest<List<LeaveInfoByEmployeeView>>;
