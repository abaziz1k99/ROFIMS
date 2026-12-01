
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class ForeignVisitFamilyInfoReposit: RepositoryBase<ForeignVisitFamilyInfo>, IForeignVisitFamilyInfo
	{
		public ForeignVisitFamilyInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
