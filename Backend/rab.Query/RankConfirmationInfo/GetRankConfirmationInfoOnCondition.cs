using MediatR;
using System.Linq.Expressions;namespace Queries.RankConfirmationInfo
{

	public record GetRankConfirmationInfoOnCondition(Expression<Func<rab.Models.RankConfirmationInfo, bool>> expression): IRequest<IQueryable<rab.Models.RankConfirmationInfo>>;

}
