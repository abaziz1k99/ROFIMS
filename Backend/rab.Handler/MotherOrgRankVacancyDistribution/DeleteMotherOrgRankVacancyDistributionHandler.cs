using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgRankVacancyDistribution;
using ViewModels;

namespace Handler.MotherOrgRankVacancyDistribution
{
    public class DeleteMotherOrgRankVacancyDistributionHandler : IRequestHandler<DeleteMotherOrgRankVacancyDistribution, ResultViewModel>
    {
        private readonly IMotherOrgRankVacancyDistribution _repo;

        public DeleteMotherOrgRankVacancyDistributionHandler(IMotherOrgRankVacancyDistribution repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(DeleteMotherOrgRankVacancyDistribution request, CancellationToken cancellationToken)
        {
            return await _repo.DeleteAsync(x => x.Id == request.Id);
        }
    }
}
