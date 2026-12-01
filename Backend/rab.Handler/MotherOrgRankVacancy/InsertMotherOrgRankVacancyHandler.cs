using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgRankVacancy;
using ViewModels;

namespace Handler.MotherOrgRankVacancy
{
    public class InsertMotherOrgRankVacancyHandler : IRequestHandler<InsertMotherOrgRankVacancy, ResultViewModel>
    {
        private readonly IMotherOrgRankVacancy _repo;

        public InsertMotherOrgRankVacancyHandler(IMotherOrgRankVacancy repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(InsertMotherOrgRankVacancy request, CancellationToken cancellationToken)
        {
            return await _repo.SaveAsync(request.Model);
        }
    }
}
