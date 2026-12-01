using MediatR;
using System.Linq.Expressions;namespace Queries.Menu
{

	public record GetAllMenu(): IRequest<IQueryable<rab.Models.Menu>>;

}
