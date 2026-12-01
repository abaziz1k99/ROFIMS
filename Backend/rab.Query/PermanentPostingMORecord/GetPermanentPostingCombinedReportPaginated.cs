using MediatR;
using ViewModels;

namespace Queries.PermanentPostingMORecord
{
    public record GetPermanentPostingCombinedReportPaginated(
        Pagination Pagination,
        string Search = null,
        DateOnly? DateFrom = null,
        DateOnly? DateTo = null,
        bool? EntryStatus = null,
        int? RabUnitId = null
    ) : IRequest<(List<PermanentPostingCombinedReportDto> Items, int TotalCount)>
    {
        /// <summary>Caller's identity user id — scopes the result to their member-type access.</summary>
        public string CurrentUserId { get; init; }
    }
}
