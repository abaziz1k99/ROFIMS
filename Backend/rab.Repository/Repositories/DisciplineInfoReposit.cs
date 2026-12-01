
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class DisciplineInfoReposit: RepositoryBase<DisciplineInfo>, IDisciplineInfo
	{
		public DisciplineInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
