using MediatR;
using System.Linq.Expressions;namespace Queries.RankEquivalent
{

	public record GetAllRankEquivalent(): IRequest<IQueryable<rab.Models.RankEquivalent>>;

}
