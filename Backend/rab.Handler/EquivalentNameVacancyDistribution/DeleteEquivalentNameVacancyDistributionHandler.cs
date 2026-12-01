using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.EquivalentNameVacancyDistribution;
using ViewModels;

namespace Handler.EquivalentNameVacancyDistribution
{
    public class DeleteEquivalentNameVacancyDistributionHandler : IRequestHandler<DeleteEquivalentNameVacancyDistribution, ResultViewModel>
    {
        private readonly IEquivalentNameVacancyDistribution _repo;

        public DeleteEquivalentNameVacancyDistributionHandler(IEquivalentNameVacancyDistribution repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(DeleteEquivalentNameVacancyDistribution request, CancellationToken cancellationToken)
        {
            return await _repo.DeleteAsync(x => x.Id == request.Id);
        }
    }
}
