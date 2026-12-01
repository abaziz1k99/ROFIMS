using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.MotherOrgVacancyLock;

namespace Handler.MotherOrgVacancyLock
{
    public class GetMotherOrgVacancyLocksByOrgHandler : IRequestHandler<GetMotherOrgVacancyLocksByOrg, IQueryable<rab.Models.MotherOrgVacancyLock>>
    {
        private readonly IMotherOrgVacancyLock _repo;

        public GetMotherOrgVacancyLocksByOrgHandler(IMotherOrgVacancyLock repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.MotherOrgVacancyLock>> Handle(GetMotherOrgVacancyLocksByOrg request, CancellationToken cancellationToken)
        {
            // Locks are GLOBAL per office (RABCodeId), independent of Mother Organization.
            // Return every lock row so the grid reflects the same lock state for any org.
            return await _repo.FindByConditionAsync(x => true);
        }
    }
}
