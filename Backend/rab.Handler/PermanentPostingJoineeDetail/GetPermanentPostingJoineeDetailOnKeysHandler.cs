using MediatR; using Interfaces; using Queries.PermanentPostingJoineeDetail;
namespace Handler.PermanentPostingJoineeDetail
{
    public class GetPermanentPostingJoineeDetailOnKeysHandler : IRequestHandler<GetPermanentPostingJoineeDetailOnKeys, IQueryable<rab.Models.PermanentPostingJoineeDetail>>
    {
        private readonly IPermanentPostingJoineeDetail _repo;
        public GetPermanentPostingJoineeDetailOnKeysHandler(IPermanentPostingJoineeDetail repo) => _repo = repo;
        public async Task<IQueryable<rab.Models.PermanentPostingJoineeDetail>> Handle(GetPermanentPostingJoineeDetailOnKeys request, CancellationToken ct)
        { try { return await _repo.FindByConditionAsync(x => x.Id == request.Id); } catch (Exception) { throw; } }
    }
}
