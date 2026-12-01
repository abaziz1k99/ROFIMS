using MediatR;
using System.Linq.Expressions;namespace Queries.LeaveInfo
{

	public record GetAllLeaveInfo(): IRequest<IQueryable<rab.Models.LeaveInfo>>;

}
