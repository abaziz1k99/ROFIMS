
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class EducationInfoReposit: RepositoryBase<EducationInfo>, IEducationInfo
	{
		public EducationInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
