
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class ExBdLeaveApplicationReposit: RepositoryBase<ExBdLeaveApplication>, IExBdLeaveApplication
	{
		public ExBdLeaveApplicationReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
