using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.EquivalentNameVacancyDistribution;
using ViewModels;
using rab.Models;

namespace Handler.EquivalentNameVacancyDistribution
{
    public class SaveEquivalentNameVacancyDistributionHandler : IRequestHandler<SaveEquivalentNameVacancyDistribution, ResultViewModel>
    {
        private readonly IEquivalentNameVacancyDistribution _distRepo;

        public SaveEquivalentNameVacancyDistributionHandler(IEquivalentNameVacancyDistribution distRepo)
        {
            _distRepo = distRepo;
        }

        public async Task<ResultViewModel> Handle(SaveEquivalentNameVacancyDistribution request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            var existingQuery = await _distRepo.FindByConditionAsync(x =>
                x.OrgId == model.OrgId && x.EquivalentNameId == model.EquivalentNameId && x.RABCodeId == model.RABCodeId);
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
