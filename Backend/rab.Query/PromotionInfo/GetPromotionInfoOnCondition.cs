using MediatR;
using System.Linq.Expressions;namespace Queries.PromotionInfo
{

	public record GetPromotionInfoOnCondition(Expression<Func<rab.Models.PromotionInfo, bool>> expression): IRequest<IQueryable<rab.Models.PromotionInfo>>;

}
