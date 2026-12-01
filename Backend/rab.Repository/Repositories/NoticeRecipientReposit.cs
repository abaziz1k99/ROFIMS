
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NoticeRecipientReposit: RepositoryBase<NoticeRecipient>, INoticeRecipient
	{
		public NoticeRecipientReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
