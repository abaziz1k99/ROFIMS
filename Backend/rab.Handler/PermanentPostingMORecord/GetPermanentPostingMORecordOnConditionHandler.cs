using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;

namespace Handler.PermanentPostingMORecord
{
    public class GetPermanentPostingMORecordOnConditionHandler : IRequestHandler<GetPermanentPostingMORecordOnCondition, IQueryable<rab.Models.PermanentPostingMORecord>>
    {
        private readonly IPermanentPostingMORecord _repo;
        public GetPermanentPostingMORecordOnConditionHandler(IPermanentPostingMORecord repo) => _repo = repo;
        public async Task<IQueryable<rab.Models.PermanentPostingMORecord>> Handle(GetPermanentPostingMORecordOnCondition request, CancellationToken cancellationToken)
        {
            try { return await _repo.FindByConditionAsync(request.expression); }
            catch (Exception) { throw; }
        }
    }
}
