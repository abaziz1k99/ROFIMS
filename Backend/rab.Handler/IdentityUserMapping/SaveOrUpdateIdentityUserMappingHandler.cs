using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Commands.IdentityUserMapping;
using Interfaces;
using MediatR;
using rab.Models;
using ViewModels;

namespace Handler.IdentityUserMapping
{
    public class SaveOrUpdateIdentityUserMappingHandler : IRequestHandler<SaveOrUpdateIdentityUserMapping, ResultViewModel>
    {
        private readonly IIdentityUserMapping _repo;

        public SaveOrUpdateIdentityUserMappingHandler(IIdentityUserMapping repo)
        {
            _repo = repo;
        }

        public async Task<ResultViewModel> Handle(SaveOrUpdateIdentityUserMapping request, CancellationToken cancellationToken)
        {
            var otherForEmployee = (await _repo.FindByConditionAsync(
                m => m.EmployeeId == request.EmployeeId && m.IdentityUserId != request.IdentityUserId)).ToList();
            if (otherForEmployee.Any())
            {
                return new ResultViewModel
                {
                    StatusCode = 409,
                    Description = "This employee is already linked to another user account. One employee can only have one user."
                };
            }

            var existing = await _repo.FindByConditionAsync(m => m.IdentityUserId == request.IdentityUserId);
            var existingList = existing.ToList();
            var mapping = existingList.FirstOrDefault();
            var now = DateTimeOffset.UtcNow;

            if (mapping != null)
            {
                mapping.EmployeeId = request.EmployeeId;
                mapping.UpdateBy = request.UpdateBy;
                mapping.DateUpdate = now;
                return await _repo.UpdateAsync(mapping);
            }

            var newMapping = new rab.Models.IdentityUserMapping
            {
                IdentityUserId = request.IdentityUserId,
                EmployeeId = request.EmployeeId,
                InsertBy = request.InsertBy,
                UpdateBy = request.UpdateBy,
                DateAdded = now,
                DateUpdate = now
            };
            return await _repo.SaveAsync(newMapping);
        }
    }
}
