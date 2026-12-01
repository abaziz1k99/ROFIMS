using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;
using ViewModels;

namespace Handler.PermanentPostingMORecord
{
    public class GetAllPermanentPostingMORecordWithEmployeeHandler
        : IRequestHandler<GetAllPermanentPostingMORecordWithEmployee, List<PermanentPostingMORecordDto>>
    {
        private readonly IPermanentPostingMORecord _repo;
        private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;

        public GetAllPermanentPostingMORecordWithEmployeeHandler(
            IPermanentPostingMORecord repo,
            IIdentityUserMemberTypeAccessQuery accessQuery)
        {
            _repo = repo;
            _accessQuery = accessQuery;
        }

        public async Task<List<PermanentPostingMORecordDto>> Handle(
            GetAllPermanentPostingMORecordWithEmployee request, CancellationToken cancellationToken)
        {
            try
            {
                // Member-type scope, same contract as the serving-members list: a caller
                // with no rows in IdentityUserMemberTypeAccess sees nothing (fail closed).
                List<int> allowedMemberTypeIds = null;
                if (!string.IsNullOrWhiteSpace(request.CurrentUserId))
                {
                    allowedMemberTypeIds = await _accessQuery.GetMemberTypeIdsByUserIdAsync(request.CurrentUserId);
                    if (allowedMemberTypeIds.Count == 0)
                        return new List<PermanentPostingMORecordDto>();
                }

                return await _repo.GetAllWithEmployeeAsync(allowedMemberTypeIds);
            }
            catch (Exception) { throw; }
        }
    }
}
