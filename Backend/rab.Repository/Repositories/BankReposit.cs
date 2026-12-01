
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class BankReposit: RepositoryBase<Bank>, IBank
	{
		public BankReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
