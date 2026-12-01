using MediatR;
using System.Linq.Expressions;namespace Queries.MotherOrg
{

	public record GetMotherOrgOnCondition(Expression<Func<rab.Models.MotherOrg, bool>> expression): IRequest<IQueryable<rab.Models.MotherOrg>>;

}
