using MediatR;
using System.Linq.Expressions;namespace Queries.LeaveInfo
{

	public record GetLeaveInfoOnCondition(Expression<Func<rab.Models.LeaveInfo, bool>> expression): IRequest<IQueryable<rab.Models.LeaveInfo>>;

}
