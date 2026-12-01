
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NoticeReposit: RepositoryBase<Notice>, INotice
	{
		public NoticeReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
