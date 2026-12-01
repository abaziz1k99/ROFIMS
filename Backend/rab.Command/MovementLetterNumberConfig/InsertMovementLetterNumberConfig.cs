using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.MovementLetterNumberConfig
{
	public record InsertMovementLetterNumberConfig(rab.Models.MovementLetterNumberConfig Model) : IRequest<ResultViewModel>;
}
