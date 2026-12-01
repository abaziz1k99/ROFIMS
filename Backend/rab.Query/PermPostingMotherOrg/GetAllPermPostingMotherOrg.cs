using MediatR;
using System.Linq.Expressions;namespace Queries.PermPostingMotherOrg
{

	public record GetAllPermPostingMotherOrg(): IRequest<IQueryable<rab.Models.PermPostingMotherOrg>>;

}
