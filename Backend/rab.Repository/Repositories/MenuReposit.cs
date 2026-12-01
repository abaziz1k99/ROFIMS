
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class MenuReposit: RepositoryBase<Menu>, IMenu
	{
		public MenuReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
