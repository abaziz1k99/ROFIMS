using rab.Models;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IMotherOrgRankVacancyDistribution : IRepositoryBase<MotherOrgRankVacancyDistribution>
    {
        Task<int> GetTotalDistributedQuantityAsync(int orgId, int motherOrgRankId);
    }
}
