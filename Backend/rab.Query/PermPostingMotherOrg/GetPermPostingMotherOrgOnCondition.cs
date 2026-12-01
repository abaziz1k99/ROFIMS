using MediatR;
using System.Linq.Expressions;namespace Queries.PermPostingMotherOrg
{

	public record GetPermPostingMotherOrgOnCondition(Expression<Func<rab.Models.PermPostingMotherOrg, bool>> expression): IRequest<IQueryable<rab.Models.PermPostingMotherOrg>>;

}
