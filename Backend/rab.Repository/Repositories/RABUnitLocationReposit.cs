
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class RABUnitLocationReposit: RepositoryBase<RABUnitLocation>, IRABUnitLocation
	{
		public RABUnitLocationReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
