using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using Commands.MotherOrgVacancyLock;
using ViewModels;

namespace Handler.MotherOrgVacancyLock
{
    public class SetMotherOrgVacancyLockHandler : IRequestHandler<SetMotherOrgVacancyLock, ResultViewModel>
    {
        private readonly IMotherOrgVacancyLock _repo;

        public SetMotherOrgVacancyLockHandler(IMotherOrgVacancyLock repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(SetMotherOrgVacancyLock request, CancellationToken cancellationToken)
        {
            var model = request.Model;
            // Lock is GLOBAL per office (RABCodeId) — not scoped to a Mother Organization.
            // Match on RABCodeId only so a single lock row governs the office across all orgs.
            var existingQuery = await _repo.FindByConditionAsync(x =>
                x.RABCodeId == model.RABCodeId);
            var existing = existingQuery.FirstOrDefault();
            if (existing != null)
            {
                existing.IsLocked = model.IsLocked;
                existing.LastUpdatedBy = model.LastUpdatedBy ?? existing.LastUpdatedBy;
                existing.Lastupdate = DateTimeOffset.UtcNow;
                return await _repo.UpdateAsync(existing);
            }
            return await _repo.SaveAsync(model);
        }
    }
}
