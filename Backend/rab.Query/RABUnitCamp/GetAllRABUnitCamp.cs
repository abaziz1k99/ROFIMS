using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitCamp
{

	public record GetAllRABUnitCamp(): IRequest<IQueryable<rab.Models.RABUnitCamp>>;

}
