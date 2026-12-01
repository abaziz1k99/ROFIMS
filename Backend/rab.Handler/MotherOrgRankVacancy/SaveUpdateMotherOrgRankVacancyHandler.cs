using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgRankVacancy;
using ViewModels;

namespace Handler.MotherOrgRankVacancy
{
    public class SaveUpdateMotherOrgRankVacancyHandler : IRequestHandler<SaveUpdateMotherOrgRankVacancy, ResultViewModel>
    {
        private readonly IMotherOrgRankVacancy _repo;

        public SaveUpdateMotherOrgRankVacancyHandler(IMotherOrgRankVacancy repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(SaveUpdateMotherOrgRankVacancy request, CancellationToken cancellationToken)
        {
            return await _repo.SaveUpdateAsync(request.Expression, request.Model);
        }
    }
}
