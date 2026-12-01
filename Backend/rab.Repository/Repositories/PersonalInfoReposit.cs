
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class PersonalInfoReposit: RepositoryBase<PersonalInfo>, IPersonalInfo
	{
		public PersonalInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
