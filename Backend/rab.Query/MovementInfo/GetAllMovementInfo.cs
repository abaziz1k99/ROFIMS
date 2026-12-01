using MediatR;
using System.Linq.Expressions;namespace Queries.MovementInfo
{

	public record GetAllMovementInfo(): IRequest<IQueryable<rab.Models.MovementInfo>>;

}
