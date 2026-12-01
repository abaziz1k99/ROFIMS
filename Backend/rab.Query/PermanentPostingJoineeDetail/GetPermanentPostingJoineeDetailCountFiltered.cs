using MediatR;
using ViewModels;

namespace Queries.PermanentPostingJoineeDetail;

/// <summary>
/// Lightweight count of new-joinee detail rows (dashboard KPI). Mirrors the
/// paginated-filtered list's filters but skips ordering, paging and projection.
/// </summary>
public record GetPermanentPostingJoineeDetailCountFiltered(
    PermanentPostingJoineeDetailFilterRequest Filter
) : IRequest<int>;
