using MediatR;
using ViewModels;

namespace Queries.PermanentPostingJoineeDetail
{
    public record GetAllPermanentPostingJoineeDetailList() : IRequest<List<PermanentPostingJoineeDetailListDto>>
    {
        /// <summary>Caller's identity user id — scopes the result to their member-type access.</summary>
        public string CurrentUserId { get; init; }
    }
}
