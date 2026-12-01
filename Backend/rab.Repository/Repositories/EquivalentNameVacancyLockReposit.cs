using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class EquivalentNameVacancyLockReposit : RepositoryBase<EquivalentNameVacancyLock>, IEquivalentNameVacancyLock
    {
        public EquivalentNameVacancyLockReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
