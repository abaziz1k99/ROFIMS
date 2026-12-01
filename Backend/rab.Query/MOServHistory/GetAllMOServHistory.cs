using MediatR;
using System.Linq.Expressions;namespace Queries.MOServHistory
{

	public record GetAllMOServHistory(): IRequest<IQueryable<rab.Models.MOServHistory>>;

}
