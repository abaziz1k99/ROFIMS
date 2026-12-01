using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.MotherOrgRankVacancy;

namespace Handler.MotherOrgRankVacancy
{
    public class GetMotherOrgRankVacancyOnKeysHandler : IRequestHandler<GetMotherOrgRankVacancyOnKeys, IQueryable<rab.Models.MotherOrgRankVacancy>>
    {
        private readonly IMotherOrgRankVacancy _repo;

        public GetMotherOrgRankVacancyOnKeysHandler(IMotherOrgRankVacancy repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.MotherOrgRankVacancy>> Handle(GetMotherOrgRankVacancyOnKeys request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(x => x.OrgId == request.OrgId && x.MotherOrgRankId == request.MotherOrgRankId);
        }
    }
}
