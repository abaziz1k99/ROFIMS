using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitLocation
{

	public record GetRABUnitLocationOnCondition(Expression<Func<rab.Models.RABUnitLocation, bool>> expression): IRequest<IQueryable<rab.Models.RABUnitLocation>>;

}
