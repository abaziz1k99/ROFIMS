
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class OnulipiConfigReposit : RepositoryBase<OnulipiConfig>, IOnulipiConfig
	{
		public OnulipiConfigReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
