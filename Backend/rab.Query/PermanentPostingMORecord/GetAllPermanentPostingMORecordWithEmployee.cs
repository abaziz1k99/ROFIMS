using MediatR;
using ViewModels;

namespace Queries.PermanentPostingMORecord
{
    public record GetAllPermanentPostingMORecordWithEmployee() : IRequest<List<PermanentPostingMORecordDto>>
    {
        /// <summary>Caller's identity user id — scopes the result to their member-type access.</summary>
        public string CurrentUserId { get; init; }
    }
}
