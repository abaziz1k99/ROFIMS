using MediatR;
using System.Linq.Expressions;namespace Queries.PromotionInfo
{

	public record GetPromotionInfoOnKeys(Int32 EmployeeID,Int32 PromotionID): IRequest<IQueryable<rab.Models.PromotionInfo>>;

}
