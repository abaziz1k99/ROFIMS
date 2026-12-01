using MediatR;
using System.Linq.Expressions;namespace Queries.RankEquivalent
{

	public record GetRankEquivalentOnKeys(Int32 EquivalentNameID,Int32 MotherOrgRankId): IRequest<IQueryable<rab.Models.RankEquivalent>>;

}
