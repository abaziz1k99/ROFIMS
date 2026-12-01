using MediatR;
using Interfaces;
using ViewModels;
using Commands.PermanentPostingMORecord;

namespace Handler.PermanentPostingMORecord
{
    public class InsertPermanentPostingMORecordHandler : IRequestHandler<InsertPermanentPostingMORecord, ResultViewModel>
    {
        private readonly IPermanentPostingMORecord _repo;
        public InsertPermanentPostingMORecordHandler(IPermanentPostingMORecord repo) => _repo = repo;
        public async Task<ResultViewModel> Handle(InsertPermanentPostingMORecord request, CancellationToken cancellationToken)
        {
            try { return await _repo.SaveAsync(request.Model); }
            catch (Exception) { throw; }
        }
    }
}
