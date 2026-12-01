
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class FamilyInfoReposit: RepositoryBase<FamilyInfo>, IFamilyInfo
	{
		public FamilyInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
