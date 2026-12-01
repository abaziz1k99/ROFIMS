using rab.Models;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IEquivalentNameVacancyDistribution : IRepositoryBase<EquivalentNameVacancyDistribution>
    {
        Task<int> GetTotalDistributedQuantityAsync(int orgId, int equivalentNameId);
    }
}
