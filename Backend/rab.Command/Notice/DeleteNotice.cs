using MediatR;
using ViewModels;

namespace Commands.Notice
{
	public record DeleteNotice(int NoticeId) : IRequest<ResultViewModel>;
}
