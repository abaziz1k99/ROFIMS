using MediatR;
using Interfaces;
using ViewModels;
using Commands.PermanentPostingMORecord;

namespace Handler.PermanentPostingMORecord
{
    public class UpdatePermanentPostingMORecordHandler : IRequestHandler<UpdatePermanentPostingMORecord, ResultViewModel>
    {
        private readonly IPermanentPostingMORecord _repo;
        public UpdatePermanentPostingMORecordHandler(IPermanentPostingMORecord repo) => _repo = repo;
        public async Task<ResultViewModel> Handle(UpdatePermanentPostingMORecord request, CancellationToken cancellationToken)
        {
            try { return await _repo.UpdateAsync(request.Model); }
            catch (Exception) { throw; }
        }
    }
}
