using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitLocation
{

	public record GetRABUnitLocationOnKeys(Int32 UnitLocationId): IRequest<IQueryable<rab.Models.RABUnitLocation>>;

}
