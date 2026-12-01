using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.MotherOrgRankVacancy;

namespace Handler.MotherOrgRankVacancy
{
    public class GetMotherOrgRankVacancyOnConditionHandler : IRequestHandler<GetMotherOrgRankVacancyOnCondition, IQueryable<rab.Models.MotherOrgRankVacancy>>
    {
        private readonly IMotherOrgRankVacancy _repo;

        public GetMotherOrgRankVacancyOnConditionHandler(IMotherOrgRankVacancy repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.MotherOrgRankVacancy>> Handle(GetMotherOrgRankVacancyOnCondition request, CancellationToken cancellationToken)
        {
            return await _repo.FindByConditionAsync(request.Expression);
        }
    }
}
