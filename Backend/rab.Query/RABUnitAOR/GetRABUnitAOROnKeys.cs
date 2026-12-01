using MediatR;
using System.Linq.Expressions;namespace Queries.RABUnitAOR
{

	public record GetRABUnitAOROnKeys(Int32 AORId): IRequest<IQueryable<rab.Models.RABUnitAOR>>;

}
