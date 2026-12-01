
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class PermPostingMotherOrgReposit: RepositoryBase<PermPostingMotherOrg>, IPermPostingMotherOrg
	{
		public PermPostingMotherOrgReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
