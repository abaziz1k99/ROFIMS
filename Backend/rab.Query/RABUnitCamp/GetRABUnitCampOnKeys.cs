using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitCamp
{

	public record GetRABUnitCampOnKeys(Int32 CampId): IRequest<IQueryable<rab.Models.RABUnitCamp>>;

}
