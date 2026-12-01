
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class RankEquivalentReposit: RepositoryBase<RankEquivalent>, IRankEquivalent
	{
		public RankEquivalentReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
