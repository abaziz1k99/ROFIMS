using Interfaces;
using MediatR;
using Queries.PermanentPostingJoineeDetail;
using ViewModels;

namespace Handler.PermanentPostingJoineeDetail;

public class GetPermanentPostingJoineeDetailPaginatedFilteredHandler
    : IRequestHandler<GetPermanentPostingJoineeDetailPaginatedFiltered, (List<PermanentPostingJoineeDetailListDto> Items, int TotalCount)>
{
    private readonly IPermanentPostingJoineeDetail _repo;

    public GetPermanentPostingJoineeDetailPaginatedFilteredHandler(IPermanentPostingJoineeDetail repo)
    {
        _repo = repo;
    }

    public async Task<(List<PermanentPostingJoineeDetailListDto> Items, int TotalCount)> Handle(
        GetPermanentPostingJoineeDetailPaginatedFiltered request,
        CancellationToken cancellationToken)
    {
        var pg = request.Pagination;
        return await _repo.GetPaginatedFilteredAsync(
            request.Filter ?? new PermanentPostingJoineeDetailFilterRequest(),
            pg.page_no,
            pg.row_per_page,
            cancellationToken);
    }
}
