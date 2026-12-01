
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class MotherOrgOfficeHeadReposit : RepositoryBase<MotherOrgOfficeHead>, IMotherOrgOfficeHead
	{
		public MotherOrgOfficeHeadReposit(IServiceProvider provider) : base(provider)
		{
		}
	}
}
