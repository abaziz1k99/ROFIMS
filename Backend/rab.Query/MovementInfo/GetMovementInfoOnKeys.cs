using MediatR;
using System.Linq.Expressions;namespace Queries.MovementInfo
{

	public record GetMovementInfoOnKeys(Int32 MovementId): IRequest<IQueryable<rab.Models.MovementInfo>>;

}
