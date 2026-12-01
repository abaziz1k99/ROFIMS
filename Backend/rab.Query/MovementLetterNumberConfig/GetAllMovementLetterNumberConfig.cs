using MediatR;

namespace Queries.MovementLetterNumberConfig
{
	public record GetAllMovementLetterNumberConfig() : IRequest<IQueryable<rab.Models.MovementLetterNumberConfig>>;
}
