using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitLocation
{

	public record GetAllRABUnitLocation(): IRequest<IQueryable<rab.Models.RABUnitLocation>>;

}
