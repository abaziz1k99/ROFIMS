using MediatR;
using System.Linq.Expressions;namespace Queries.MotherOrg
{

	public record GetAllMotherOrg(): IRequest<IQueryable<rab.Models.MotherOrg>>;

}
