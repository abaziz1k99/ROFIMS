using MediatR;
using System.Linq.Expressions;namespace Queries.RankEquivalent
{

	public record GetRankEquivalentOnCondition(Expression<Func<rab.Models.RankEquivalent, bool>> expression): IRequest<IQueryable<rab.Models.RankEquivalent>>;

}
