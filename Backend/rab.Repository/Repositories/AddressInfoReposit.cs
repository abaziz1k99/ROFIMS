
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class AddressInfoReposit: RepositoryBase<AddressInfo>, IAddressInfo
	{
		public AddressInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
