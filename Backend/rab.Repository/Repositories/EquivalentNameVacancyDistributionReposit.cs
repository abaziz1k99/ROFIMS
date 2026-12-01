using Interfaces;
using Microsoft.EntityFrameworkCore;
using rab.Models;
using Repository;

namespace Repositories
{
    public class EquivalentNameVacancyDistributionReposit : RepositoryBase<EquivalentNameVacancyDistribution>, IEquivalentNameVacancyDistribution
    {
        private readonly Entity _db;

        public EquivalentNameVacancyDistributionReposit(IServiceProvider provider, Entity dbContext) : base(provider)
        {
            _db = dbContext;
        }

        public async Task<int> GetTotalDistributedQuantityAsync(int orgId, int equivalentNameId)
        {
            var sum = await _db.EquivalentNameVacancyDistribution
                .AsNoTracking()
                .Where(d => d.OrgId == orgId && d.EquivalentNameId == equivalentNameId)
                .SumAsync(d => d.Quantity);
            return sum;
        }
    }
}
