using MediatR;

namespace Queries.LeaveCardNumberConfig
{
	public record GetAllLeaveCardNumberConfig() : IRequest<IQueryable<rab.Models.LeaveCardNumberConfig>>;
}
