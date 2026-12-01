
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class PromotionInfoReposit: RepositoryBase<PromotionInfo>, IPromotionInfo
	{
		public PromotionInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
