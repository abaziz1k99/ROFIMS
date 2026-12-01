
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class LeaveInfoReposit: RepositoryBase<LeaveInfo>, ILeaveInfo
	{
		public LeaveInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
