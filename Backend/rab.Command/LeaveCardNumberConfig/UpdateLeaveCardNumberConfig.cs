using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.LeaveCardNumberConfig
{
	public record UpdateLeaveCardNumberConfig(rab.Models.LeaveCardNumberConfig Model) : IRequest<ResultViewModel>;
}
