using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.MotherOrgRankVacancyDistribution;

namespace Handler.MotherOrgRankVacancyDistribution
{
    public class GetMotherOrgRankVacancyDistributionByVacancyHandler : IRequestHandler<GetMotherOrgRankVacancyDistributionByVacancy, IQueryable<rab.Models.MotherOrgRankVacancyDistribution>>
    {
        private readonly IMotherOrgRankVacancyDistribution _repo;

        public GetMotherOrgRankVacancyDistributionByVacancyHandler(IMotherOrgRankVacancyDistribution repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.MotherOrgRankVacancyDistribution>> Handle(GetMotherOrgRankVacancyDistributionByVacancy request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(x => x.OrgId == request.OrgId && x.MotherOrgRankId == request.MotherOrgRankId);
        }
    }
}
