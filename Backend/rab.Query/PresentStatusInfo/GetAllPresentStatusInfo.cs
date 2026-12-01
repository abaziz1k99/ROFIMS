using MediatR;
using System.Linq.Expressions;namespace Queries.PresentStatusInfo
{

	public record GetAllPresentStatusInfo(): IRequest<IQueryable<rab.Models.PresentStatusInfo>>;

}
