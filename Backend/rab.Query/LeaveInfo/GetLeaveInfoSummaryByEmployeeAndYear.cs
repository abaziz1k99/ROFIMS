using MediatR;
using rab.Models;

namespace Queries.LeaveInfo;

public record GetLeaveInfoSummaryByEmployeeAndYear(int EmployeeId, int Year) : IRequest<List<LeaveInfoSummaryItem>>;
