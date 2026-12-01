using MediatR;
using System.Linq.Expressions;namespace Queries.LeaveInfo
{

	public record GetLeaveInfoOnKeys(Int32 EmployeeId,Int32 LeaveId): IRequest<IQueryable<rab.Models.LeaveInfo>>;

}
