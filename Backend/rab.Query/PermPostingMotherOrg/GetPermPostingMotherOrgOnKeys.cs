using MediatR;
using System.Linq.Expressions;namespace Queries.PermPostingMotherOrg
{

	public record GetPermPostingMotherOrgOnKeys(Int32 PermPostingId,Int32 EmployeeId): IRequest<IQueryable<rab.Models.PermPostingMotherOrg>>;

}
