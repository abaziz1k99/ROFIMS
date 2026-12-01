using MediatR;
using System.Linq.Expressions;namespace Queries.Menu
{

	public record GetMenuOnKeys(Int32 Id): IRequest<IQueryable<rab.Models.Menu>>;

}
