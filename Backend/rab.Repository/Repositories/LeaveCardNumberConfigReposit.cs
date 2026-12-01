
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class LeaveCardNumberConfigReposit : RepositoryBase<LeaveCardNumberConfig>, ILeaveCardNumberConfig
	{
		public LeaveCardNumberConfigReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
