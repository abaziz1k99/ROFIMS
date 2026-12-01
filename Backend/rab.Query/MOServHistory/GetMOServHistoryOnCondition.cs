using MediatR;
using System.Linq.Expressions;namespace Queries.MOServHistory
{

	public record GetMOServHistoryOnCondition(Expression<Func<rab.Models.MOServHistory, bool>> expression): IRequest<IQueryable<rab.Models.MOServHistory>>;

}
