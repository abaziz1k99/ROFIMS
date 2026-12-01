using MediatR;

namespace Queries.LeaveCardNumberConfig
{
	public record GetLeaveCardNumberConfigOnKeys(int ConfigId) : IRequest<IQueryable<rab.Models.LeaveCardNumberConfig>>;
}
