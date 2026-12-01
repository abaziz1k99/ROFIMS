
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class NomineeInfoReposit: RepositoryBase<NomineeInfo>, INomineeInfo
	{
		public NomineeInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
