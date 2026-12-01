using MediatR;
using System.Linq.Expressions;namespace Queries.MotherOrg
{

	public record GetMotherOrgOnKeys(Int32 OrgId): IRequest<IQueryable<rab.Models.MotherOrg>>;

}
