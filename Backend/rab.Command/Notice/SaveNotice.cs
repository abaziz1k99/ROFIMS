using MediatR;
using ViewModels;

namespace Commands.Notice
{
	/// <summary>Insert (NoticeId == 0) or update (&gt;0) a notice, including its
	/// specific-recipient set and Hangfire auto-expiry scheduling.</summary>
	public record SaveNotice(NoticeSaveDto Dto, string Actor, string ActorUserId = null) : IRequest<ResultViewModel>;
}
