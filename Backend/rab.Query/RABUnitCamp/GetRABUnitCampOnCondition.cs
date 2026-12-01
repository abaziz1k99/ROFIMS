using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitCamp
{

	public record GetRABUnitCampOnCondition(Expression<Func<rab.Models.RABUnitCamp, bool>> expression): IRequest<IQueryable<rab.Models.RABUnitCamp>>;

}
