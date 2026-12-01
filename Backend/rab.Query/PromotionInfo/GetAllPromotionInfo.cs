using MediatR;
using System.Linq.Expressions;namespace Queries.PromotionInfo
{

	public record GetAllPromotionInfo(): IRequest<IQueryable<rab.Models.PromotionInfo>>;

}
