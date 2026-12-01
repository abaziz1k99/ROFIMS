
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class MotherOrgReposit: RepositoryBase<MotherOrg>, IMotherOrg
	{
		public MotherOrgReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
