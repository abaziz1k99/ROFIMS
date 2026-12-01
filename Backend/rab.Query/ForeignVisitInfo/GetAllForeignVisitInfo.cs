using MediatR;
using System.Linq.Expressions;namespace Queries.ForeignVisitInfo
{

	public record GetAllForeignVisitInfo(): IRequest<IQueryable<rab.Models.ForeignVisitInfo>>;

}
