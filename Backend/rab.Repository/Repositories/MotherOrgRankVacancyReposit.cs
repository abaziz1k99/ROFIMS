using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class MotherOrgRankVacancyReposit : RepositoryBase<MotherOrgRankVacancy>, IMotherOrgRankVacancy
    {
        public MotherOrgRankVacancyReposit(IServiceProvider provider) : base(provider)
        {
        }
    }
}
