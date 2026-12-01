using MediatR;
using ViewModels;

namespace Commands.Notice
{
	/// <summary>Manually deactivate a notice (sets IsActive = false) and cancel
	/// any pending Hangfire expiry job.</summary>
	public record DeactivateNotice(int NoticeId, string Actor) : IRequest<ResultViewModel>;
}
