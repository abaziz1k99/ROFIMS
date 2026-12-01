using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;

namespace Handler.PermanentPostingMORecord
{
    public class GetPermanentPostingMORecordOnKeysHandler : IRequestHandler<GetPermanentPostingMORecordOnKeys, IQueryable<rab.Models.PermanentPostingMORecord>>
    {
        private readonly IPermanentPostingMORecord _repo;
        public GetPermanentPostingMORecordOnKeysHandler(IPermanentPostingMORecord repo) => _repo = repo;
        public async Task<IQueryable<rab.Models.PermanentPostingMORecord>> Handle(GetPermanentPostingMORecordOnKeys request, CancellationToken cancellationToken)
        {
            try { return await _repo.FindByConditionAsync(x => x.Id == request.Id); }
            catch (Exception) { throw; }
        }
    }
}
