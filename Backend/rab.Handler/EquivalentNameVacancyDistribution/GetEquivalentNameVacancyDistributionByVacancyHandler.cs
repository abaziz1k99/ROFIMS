using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.EquivalentNameVacancyDistribution;

namespace Handler.EquivalentNameVacancyDistribution
{
    public class GetEquivalentNameVacancyDistributionByVacancyHandler : IRequestHandler<GetEquivalentNameVacancyDistributionByVacancy, IQueryable<rab.Models.EquivalentNameVacancyDistribution>>
    {
        private readonly IEquivalentNameVacancyDistribution _repo;

        public GetEquivalentNameVacancyDistributionByVacancyHandler(IEquivalentNameVacancyDistribution repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.EquivalentNameVacancyDistribution>> Handle(GetEquivalentNameVacancyDistributionByVacancy request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(x => x.OrgId == request.OrgId && x.EquivalentNameId == request.EquivalentNameId);
        }
    }
}
