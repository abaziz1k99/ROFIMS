
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class PresentStatusInfoReposit: RepositoryBase<PresentStatusInfo>, IPresentStatusInfo
	{
		public PresentStatusInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
