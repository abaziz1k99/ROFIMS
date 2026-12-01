using rab.Models;
using ViewModels;
using MediatR;

namespace Commands.LeaveCardNumberConfig
{
	public record InsertLeaveCardNumberConfig(rab.Models.LeaveCardNumberConfig Model) : IRequest<ResultViewModel>;
}
