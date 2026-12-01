using ViewModels;
using MediatR;

namespace Commands.MovementInfo
{
	public record RecordMovementReturn(RecordMovementReturnRequest Model) : IRequest<ResultViewModel>;
}
