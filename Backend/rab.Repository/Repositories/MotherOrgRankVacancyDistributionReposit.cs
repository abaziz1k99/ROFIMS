using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repository;

namespace Repositories
{
    public class MotherOrgRankVacancyDistributionReposit : RepositoryBase<MotherOrgRankVacancyDistribution>, IMotherOrgRankVacancyDistribution
    {
        private readonly Entity _db;

        public MotherOrgRankVacancyDistributionReposit(IServiceProvider provider, Entity dbContext) : base(provider)
        {
            _db = dbContext;
        }

        public async Task<int> GetTotalDistributedQuantityAsync(int orgId, int motherOrgRankId)
        {
            var sum = await _db.MotherOrgRankVacancyDistribution
                .AsNoTracking()
                .Where(d => d.OrgId == orgId && d.MotherOrgRankId == motherOrgRankId)
                .SumAsync(d => d.Quantity);
            return sum;
        }
    }
}
