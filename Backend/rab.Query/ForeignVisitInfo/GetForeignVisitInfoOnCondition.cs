using MediatR;
using System.Linq.Expressions;namespace Queries.ForeignVisitInfo
{

	public record GetForeignVisitInfoOnCondition(Expression<Func<rab.Models.ForeignVisitInfo, bool>> expression): IRequest<IQueryable<rab.Models.ForeignVisitInfo>>;

}
