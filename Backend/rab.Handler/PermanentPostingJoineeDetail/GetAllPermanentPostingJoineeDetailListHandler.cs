using MediatR;
using Interfaces;
using Queries.PermanentPostingJoineeDetail;
using ViewModels;

namespace Handler.PermanentPostingJoineeDetail
{
    public class GetAllPermanentPostingJoineeDetailListHandler
        : IRequestHandler<GetAllPermanentPostingJoineeDetailList, List<PermanentPostingJoineeDetailListDto>>
    {
        private readonly IPermanentPostingJoineeDetail _repo;
        private readonly IIdentityUserMemberTypeAccessQuery _accessQuery;

        public GetAllPermanentPostingJoineeDetailListHandler(
            IPermanentPostingJoineeDetail repo,
            IIdentityUserMemberTypeAccessQuery accessQuery)
        {
            _repo = repo;
            _accessQuery = accessQuery;
        }

        public async Task<List<PermanentPostingJoineeDetailListDto>> Handle(
            GetAllPermanentPostingJoineeDetailList request, CancellationToken cancellationToken)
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
                        return new List<PermanentPostingJoineeDetailListDto>();
                }

                return await _repo.GetAllListAsync(allowedMemberTypeIds);
            }
            catch (Exception) { throw; }
        }
    }
}
