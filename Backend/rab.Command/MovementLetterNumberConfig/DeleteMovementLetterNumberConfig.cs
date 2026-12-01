using ViewModels;
using MediatR;

namespace Commands.MovementLetterNumberConfig
{
	public record DeleteMovementLetterNumberConfig(int ConfigId) : IRequest<ResultViewModel>;
}
