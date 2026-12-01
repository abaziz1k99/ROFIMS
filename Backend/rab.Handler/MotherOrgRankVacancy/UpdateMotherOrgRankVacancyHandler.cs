using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgRankVacancy;
using ViewModels;

namespace Handler.MotherOrgRankVacancy
{
    public class UpdateMotherOrgRankVacancyHandler : IRequestHandler<UpdateMotherOrgRankVacancy, ResultViewModel>
    {
        private readonly IMotherOrgRankVacancy _repo;

        public UpdateMotherOrgRankVacancyHandler(IMotherOrgRankVacancy repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(UpdateMotherOrgRankVacancy request, CancellationToken cancellationToken)
        {
            return await _repo.UpdateAsync(request.Model);
        }
    }
}
