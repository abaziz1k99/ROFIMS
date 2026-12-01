
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class AdditionalRemarksInfoReposit: RepositoryBase<AdditionalRemarksInfo>, IAdditionalRemarksInfo
	{
		public AdditionalRemarksInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
