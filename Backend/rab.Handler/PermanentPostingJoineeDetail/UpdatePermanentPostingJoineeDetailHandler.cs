using MediatR; using Interfaces; using ViewModels; using Commands.PermanentPostingJoineeDetail;
namespace Handler.PermanentPostingJoineeDetail
{
    public class UpdatePermanentPostingJoineeDetailHandler : IRequestHandler<UpdatePermanentPostingJoineeDetail, ResultViewModel>
    {
        private readonly IPermanentPostingJoineeDetail _repo;
        public UpdatePermanentPostingJoineeDetailHandler(IPermanentPostingJoineeDetail repo) => _repo = repo;
        public async Task<ResultViewModel> Handle(UpdatePermanentPostingJoineeDetail request, CancellationToken ct)
        { try { return await _repo.UpdateAsync(request.Model); } catch (Exception) { throw; } }
    }
}
