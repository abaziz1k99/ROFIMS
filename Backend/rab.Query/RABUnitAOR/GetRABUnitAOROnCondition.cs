using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitAOR
{

	public record GetRABUnitAOROnCondition(Expression<Func<rab.Models.RABUnitAOR, bool>> expression): IRequest<IQueryable<rab.Models.RABUnitAOR>>;

}
