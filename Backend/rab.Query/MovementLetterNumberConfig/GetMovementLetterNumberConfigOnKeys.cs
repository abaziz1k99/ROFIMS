using MediatR;

namespace Queries.MovementLetterNumberConfig
{
	public record GetMovementLetterNumberConfigOnKeys(int ConfigId) : IRequest<IQueryable<rab.Models.MovementLetterNumberConfig>>;
}
