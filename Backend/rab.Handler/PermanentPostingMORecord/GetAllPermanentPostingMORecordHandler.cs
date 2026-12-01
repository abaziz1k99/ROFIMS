using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;

namespace Handler.PermanentPostingMORecord
{
    public class GetAllPermanentPostingMORecordHandler : IRequestHandler<GetAllPermanentPostingMORecord, IQueryable<rab.Models.PermanentPostingMORecord>>
    {
        private readonly IPermanentPostingMORecord _repo;
        public GetAllPermanentPostingMORecordHandler(IPermanentPostingMORecord repo) => _repo = repo;
        public async Task<IQueryable<rab.Models.PermanentPostingMORecord>> Handle(GetAllPermanentPostingMORecord request, CancellationToken cancellationToken)
        {
            try { return await _repo.FindAllAsync(); }
            catch (Exception) { throw; }
        }
    }
}
