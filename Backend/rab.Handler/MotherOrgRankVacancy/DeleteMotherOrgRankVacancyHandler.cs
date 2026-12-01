using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgRankVacancy;
using ViewModels;

namespace Handler.MotherOrgRankVacancy
{
    public class DeleteMotherOrgRankVacancyHandler : IRequestHandler<DeleteMotherOrgRankVacancy, ResultViewModel>
    {
        private readonly IMotherOrgRankVacancy _repo;

        public DeleteMotherOrgRankVacancyHandler(IMotherOrgRankVacancy repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(DeleteMotherOrgRankVacancy request, CancellationToken cancellationToken)
        {
            return await _repo.DeleteAsync(x => x.OrgId == request.OrgId && x.MotherOrgRankId == request.MotherOrgRankId);
        }
    }
}
