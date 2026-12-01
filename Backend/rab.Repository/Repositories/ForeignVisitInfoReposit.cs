
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class ForeignVisitInfoReposit: RepositoryBase<ForeignVisitInfo>, IForeignVisitInfo
	{
		public ForeignVisitInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
