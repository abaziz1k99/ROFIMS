using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.MovementLetterNumberConfig
{
	public record UpdateMovementLetterNumberConfig(rab.Models.MovementLetterNumberConfig Model) : IRequest<ResultViewModel>;
}
