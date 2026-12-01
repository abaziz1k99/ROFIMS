using MediatR;

namespace Queries.PermanentPostingMORecord
{
    /// <summary>
    /// Lightweight count of posted-out MO records (dashboard KPI). Mirrors the
    /// paginated list's filters but skips ordering, paging and projection.
    /// </summary>
    public record GetPermanentPostingMORecordCount(
        string Search = null,
        DateOnly? DateFrom = null,
        DateOnly? DateTo = null
    ) : IRequest<int>;
}
