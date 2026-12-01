using MediatR;
using ViewModels;

namespace Queries.PermanentPostingJoineeDetail;

public record GetPermanentPostingJoineeDetailPaginatedFiltered(
    Pagination Pagination,
    PermanentPostingJoineeDetailFilterRequest Filter
) : IRequest<(List<PermanentPostingJoineeDetailListDto> Items, int TotalCount)>;
