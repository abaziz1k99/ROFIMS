using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class MotherOrgVacancyLockReposit : RepositoryBase<MotherOrgVacancyLock>, IMotherOrgVacancyLock
    {
        public MotherOrgVacancyLockReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
