using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgRankVacancyDistribution;
using ViewModels;
using rab.Models;

namespace Handler.MotherOrgRankVacancyDistribution
{
    public class UpdateMotherOrgRankVacancyDistributionHandler : IRequestHandler<UpdateMotherOrgRankVacancyDistribution, ResultViewModel>
    {
        private readonly IMotherOrgRankVacancyDistribution _distRepo;

        public UpdateMotherOrgRankVacancyDistributionHandler(IMotherOrgRankVacancyDistribution distRepo)
        {
            _distRepo = distRepo;
        }

        public async Task<ResultViewModel> Handle(UpdateMotherOrgRankVacancyDistribution request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            var existingQuery = await _distRepo.FindByConditionAsync(x => x.Id == model.Id);
            var existing = existingQuery.FirstOrDefault();
            if (existing == null)
            {
                return new ResultViewModel { StatusCode = 404, Description = "Distribution record not found." };
            }
            existing.Quantity = model.Quantity;
            existing.LastUpdatedBy = model.LastUpdatedBy ?? "System";
            existing.Lastupdate = DateTimeOffset.UtcNow;
            return await _distRepo.UpdateAsync(existing);
        }
    }
}
