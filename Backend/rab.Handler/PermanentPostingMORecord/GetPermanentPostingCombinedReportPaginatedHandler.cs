using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;
using ViewModels;

namespace Handler.PermanentPostingMORecord
{
    public class GetPermanentPostingCombinedReportPaginatedHandler
        : IRequestHandler<GetPermanentPostingCombinedReportPaginated, (List<PermanentPostingCombinedReportDto> Items, int TotalCount)>
    {
        private readonly IPermanentPostingMORecord _repo;
        private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;

        public GetPermanentPostingCombinedReportPaginatedHandler(
            IPermanentPostingMORecord repo,
            IIdentityUserMemberTypeAccessQuery accessQuery)
        {
            _repo = repo;
            _accessQuery = accessQuery;
        }

        public async Task<(List<PermanentPostingCombinedReportDto> Items, int TotalCount)> Handle(
            GetPermanentPostingCombinedReportPaginated request, CancellationToken cancellationToken)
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
                        return (new List<PermanentPostingCombinedReportDto>(), 0);
                }

                return await _repo.GetCombinedReportPaginatedAsync(
                    request.Pagination, request.Search, request.DateFrom, request.DateTo, request.EntryStatus,
                    allowedMemberTypeIds, request.RabUnitId);
            }
            catch (Exception) { throw; }
        }
    }
}
