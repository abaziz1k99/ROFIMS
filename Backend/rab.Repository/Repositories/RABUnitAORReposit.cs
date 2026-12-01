
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class RABUnitAORReposit: RepositoryBase<RABUnitAOR>, IRABUnitAOR
	{
		public RABUnitAORReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
