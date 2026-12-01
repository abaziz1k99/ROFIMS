using MediatR; using Interfaces; using Queries.PermanentPostingJoineeDetail;
namespace Handler.PermanentPostingJoineeDetail
{
    public class GetAllPermanentPostingJoineeDetailHandler : IRequestHandler<GetAllPermanentPostingJoineeDetail, IQueryable<rab.Models.PermanentPostingJoineeDetail>>
    {
        private readonly IPermanentPostingJoineeDetail _repo;
        public GetAllPermanentPostingJoineeDetailHandler(IPermanentPostingJoineeDetail repo) => _repo = repo;
        public async Task<IQueryable<rab.Models.PermanentPostingJoineeDetail>> Handle(GetAllPermanentPostingJoineeDetail request, CancellationToken ct)
        { try { return await _repo.FindAllAsync(); } catch (Exception) { throw; } }
    }
}
