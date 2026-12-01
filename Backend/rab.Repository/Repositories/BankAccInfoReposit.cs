
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class BankAccInfoReposit: RepositoryBase<BankAccInfo>, IBankAccInfo
	{
		public BankAccInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
