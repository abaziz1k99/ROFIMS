using MediatR;
using System.Linq.Expressions;namespace Queries.PresentStatusInfo
{

	public record GetPresentStatusInfoOnCondition(Expression<Func<rab.Models.PresentStatusInfo, bool>> expression): IRequest<IQueryable<rab.Models.PresentStatusInfo>>;

}
