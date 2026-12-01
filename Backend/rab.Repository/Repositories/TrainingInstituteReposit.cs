
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
	public class TrainingInstituteReposit: RepositoryBase<TrainingInstitute>, ITrainingInstitute
	{
		public TrainingInstituteReposit(IServiceProvider provider):base(provider)
		{
		}
	}
}
