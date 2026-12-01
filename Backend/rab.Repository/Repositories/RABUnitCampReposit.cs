
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class RABUnitCampReposit: RepositoryBase<RABUnitCamp>, IRABUnitCamp
	{
		public RABUnitCampReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
