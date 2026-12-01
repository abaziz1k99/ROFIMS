using ViewModels;
using MediatR;

namespace Commands.LeaveCardNumberConfig
{
	public record DeleteLeaveCardNumberConfig(int ConfigId) : IRequest<ResultViewModel>;
}
