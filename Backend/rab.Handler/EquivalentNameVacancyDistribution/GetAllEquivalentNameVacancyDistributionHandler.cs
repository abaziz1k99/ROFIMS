using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.EquivalentNameVacancyDistribution;

namespace Handler.EquivalentNameVacancyDistribution
{
    public class GetAllEquivalentNameVacancyDistributionHandler : IRequestHandler<GetAllEquivalentNameVacancyDistribution, IQueryable<rab.Models.EquivalentNameVacancyDistribution>>
    {
        private readonly IEquivalentNameVacancyDistribution _repo;

        public GetAllEquivalentNameVacancyDistributionHandler(IEquivalentNameVacancyDistribution repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.EquivalentNameVacancyDistribution>> Handle(GetAllEquivalentNameVacancyDistribution request, CancellationToken cancellationToken)
        {
            return await _repo.FindAllAsync();
        }
    }
}
