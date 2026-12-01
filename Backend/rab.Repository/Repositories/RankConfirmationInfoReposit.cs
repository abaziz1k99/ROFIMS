
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class RankConfirmationInfoReposit: RepositoryBase<RankConfirmationInfo>, IRankConfirmationInfo
	{
		public RankConfirmationInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
