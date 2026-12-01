using MediatR; using Interfaces; using Queries.PermanentPostingJoineeDetail;
namespace Handler.PermanentPostingJoineeDetail
{
    public class GetPermanentPostingJoineeDetailOnConditionHandler : IRequestHandler<GetPermanentPostingJoineeDetailOnCondition, IQueryable<rab.Models.PermanentPostingJoineeDetail>>
    {
        private readonly IPermanentPostingJoineeDetail _repo;
        public GetPermanentPostingJoineeDetailOnConditionHandler(IPermanentPostingJoineeDetail repo) => _repo = repo;
        public async Task<IQueryable<rab.Models.PermanentPostingJoineeDetail>> Handle(GetPermanentPostingJoineeDetailOnCondition request, CancellationToken ct)
        { try { return await _repo.FindByConditionAsync(request.expression); } catch (Exception) { throw; } }
    }
}
