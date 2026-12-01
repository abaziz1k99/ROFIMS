
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class CourseInfoReposit: RepositoryBase<CourseInfo>, ICourseInfo
	{
		public CourseInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
