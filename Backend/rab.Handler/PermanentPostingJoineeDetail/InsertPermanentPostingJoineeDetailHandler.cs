using MediatR; using Interfaces; using ViewModels; using Commands.PermanentPostingJoineeDetail;
namespace Handler.PermanentPostingJoineeDetail
{
    public class InsertPermanentPostingJoineeDetailHandler : IRequestHandler<InsertPermanentPostingJoineeDetail, ResultViewModel>
    {
        private readonly IPermanentPostingJoineeDetail _repo;
        public InsertPermanentPostingJoineeDetailHandler(IPermanentPostingJoineeDetail repo) => _repo = repo;
        public async Task<ResultViewModel> Handle(InsertPermanentPostingJoineeDetail request, CancellationToken ct)
        { try { return await _repo.SaveAsync(request.Model); } catch (Exception) { throw; } }
    }
}
