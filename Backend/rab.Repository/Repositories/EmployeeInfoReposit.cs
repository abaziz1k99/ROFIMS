
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class EmployeeInfoReposit: RepositoryBase<EmployeeInfo>, IEmployeeInfo
	{
		public EmployeeInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
