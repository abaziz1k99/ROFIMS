
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class MOServHistoryReposit: RepositoryBase<MOServHistory>, IMOServHistory
	{
		public MOServHistoryReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
