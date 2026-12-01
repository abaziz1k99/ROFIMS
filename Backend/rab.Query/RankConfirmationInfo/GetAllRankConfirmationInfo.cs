using MediatR;
using System.Linq.Expressions;namespace Queries.RankConfirmationInfo
{

	public record GetAllRankConfirmationInfo(): IRequest<IQueryable<rab.Models.RankConfirmationInfo>>;

}
