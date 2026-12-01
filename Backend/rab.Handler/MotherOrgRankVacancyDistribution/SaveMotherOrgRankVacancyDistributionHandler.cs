using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgRankVacancyDistribution;
using ViewModels;
using rab.Models;

namespace Handler.MotherOrgRankVacancyDistribution
{
    public class SaveMotherOrgRankVacancyDistributionHandler : IRequestHandler<SaveMotherOrgRankVacancyDistribution, ResultViewModel>
    {
        private readonly IMotherOrgRankVacancyDistribution _distRepo;

        public SaveMotherOrgRankVacancyDistributionHandler(IMotherOrgRankVacancyDistribution distRepo)
        {
            _distRepo = distRepo;
        }

        public async Task<ResultViewModel> Handle(SaveMotherOrgRankVacancyDistribution request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            var existingQuery = await _distRepo.FindByConditionAsync(x =>
                x.OrgId == model.OrgId && x.MotherOrgRankId == model.MotherOrgRankId && x.RABCodeId == model.RABCodeId);
            var existing = existingQuery.FirstOrDefault();
            if (existing != null)
            {
                existing.Quantity = model.Quantity;
                existing.LastUpdatedBy = model.LastUpdatedBy ?? existing.LastUpdatedBy;
                existing.Lastupdate = DateTimeOffset.UtcNow;
                return await _distRepo.UpdateAsync(existing);
            }
            return await _distRepo.SaveAsync(model);
        }
    }
}
