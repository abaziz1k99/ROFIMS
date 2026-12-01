using MediatR;
using rab.Models;

namespace Queries.LeaveInfo;

public record GetLeaveInfoByEmployeeView(int EmployeeId) : IRequest<List<LeaveInfoByEmployeeView>>;
