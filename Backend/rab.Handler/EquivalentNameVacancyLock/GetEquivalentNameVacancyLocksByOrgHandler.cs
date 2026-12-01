using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.EquivalentNameVacancyLock;

namespace Handler.EquivalentNameVacancyLock
{
    public class GetEquivalentNameVacancyLocksByOrgHandler : IRequestHandler<GetEquivalentNameVacancyLocksByOrg, IQueryable<rab.Models.EquivalentNameVacancyLock>>
    {
        private readonly IEquivalentNameVacancyLock _repo;

        public GetEquivalentNameVacancyLocksByOrgHandler(IEquivalentNameVacancyLock repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.EquivalentNameVacancyLock>> Handle(GetEquivalentNameVacancyLocksByOrg request, CancellationToken cancellationToken)
        {
            // Locks are GLOBAL per office (RABCodeId), independent of Mother Organization.
            // Return every lock row so the grid reflects the same lock state for any org.
            return await _repo.FindByConditionAsync(x => true);
        }
    }
}
