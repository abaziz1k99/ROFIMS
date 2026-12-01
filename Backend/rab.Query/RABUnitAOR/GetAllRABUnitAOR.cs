using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitAOR
{

	public record GetAllRABUnitAOR(): IRequest<IQueryable<rab.Models.RABUnitAOR>>;

}
