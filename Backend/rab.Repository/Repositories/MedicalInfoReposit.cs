
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class MedicalInfoReposit: RepositoryBase<MedicalInfo>, IMedicalInfo
	{
		public MedicalInfoReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
