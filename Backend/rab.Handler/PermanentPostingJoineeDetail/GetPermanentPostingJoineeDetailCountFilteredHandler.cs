using Interfaces;
using MediatR;
using Queries.PermanentPostingJoineeDetail;
using ViewModels;

namespace Handler.PermanentPostingJoineeDetail;

public class GetPermanentPostingJoineeDetailCountFilteredHandler
    : IRequestHandler<GetPermanentPostingJoineeDetailCountFiltered, int>
{
    private readonly IPermanentPostingJoineeDetail _repo;

    public GetPermanentPostingJoineeDetailCountFilteredHandler(IPermanentPostingJoineeDetail repo)
    {
        _repo = repo;
    }

    public async Task<int> Handle(
        GetPermanentPostingJoineeDetailCountFiltered request,
        CancellationToken cancellationToken)
    {
        return await _repo.GetCountFilteredAsync(
            request.Filter ?? new PermanentPostingJoineeDetailFilterRequest(),
            cancellationToken);
    }
}
