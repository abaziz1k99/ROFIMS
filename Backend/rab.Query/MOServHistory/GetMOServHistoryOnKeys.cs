using MediatR;
using System.Linq.Expressions;namespace Queries.MOServHistory
{

	public record GetMOServHistoryOnKeys(Int32 ServHisID): IRequest<IQueryable<rab.Models.MOServHistory>>;

}
