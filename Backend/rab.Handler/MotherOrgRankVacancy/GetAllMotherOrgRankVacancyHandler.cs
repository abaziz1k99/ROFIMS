using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Queries.MotherOrgRankVacancy;

namespace Handler.MotherOrgRankVacancy
{
    public class GetAllMotherOrgRankVacancyHandler : IRequestHandler<GetAllMotherOrgRankVacancy, IQueryable<rab.Models.MotherOrgRankVacancy>>
    {
        private readonly IMotherOrgRankVacancy _repo;

        public GetAllMotherOrgRankVacancyHandler(IMotherOrgRankVacancy repo)
        {
            _repo = repo;
        }

        public async Task<IQueryable<rab.Models.MotherOrgRankVacancy>> Handle(GetAllMotherOrgRankVacancy request, CancellationToken cancellationToken)
        {
            return await _repo.FindAllAsync();
        }
    }
}
