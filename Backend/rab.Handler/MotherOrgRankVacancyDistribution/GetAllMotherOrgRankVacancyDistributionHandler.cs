using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.MotherOrgRankVacancyDistribution;

namespace Handler.MotherOrgRankVacancyDistribution
{
    public class GetAllMotherOrgRankVacancyDistributionHandler : IRequestHandler<GetAllMotherOrgRankVacancyDistribution, IQueryable<rab.Models.MotherOrgRankVacancyDistribution>>
    {
        private readonly IMotherOrgRankVacancyDistribution _repo;

        public GetAllMotherOrgRankVacancyDistributionHandler(IMotherOrgRankVacancyDistribution repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.MotherOrgRankVacancyDistribution>> Handle(GetAllMotherOrgRankVacancyDistribution request, CancellationToken cancellationToken)
        {
            return await _repo.FindAllAsync();
        }
    }
}
