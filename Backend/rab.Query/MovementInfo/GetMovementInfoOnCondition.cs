using MediatR;
using System.Linq.Expressions;namespace Queries.MovementInfo
{

	public record GetMovementInfoOnCondition(Expression<Func<rab.Models.MovementInfo, bool>> expression): IRequest<IQueryable<rab.Models.MovementInfo>>;

}
