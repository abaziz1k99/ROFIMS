using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;

namespace Handler.PermanentPostingMORecord
{
    public class GetPermanentPostingMORecordCountHandler
        : IRequestHandler<GetPermanentPostingMORecordCount, int>
    {
        private readonly IPermanentPostingMORecord _repo;
        public GetPermanentPostingMORecordCountHandler(IPermanentPostingMORecord repo) => _repo = repo;

        public async Task<int> Handle(
            GetPermanentPostingMORecordCount request, CancellationToken cancellationToken)
        {
            return await _repo.GetAllWithEmployeeCountAsync(
                request.Search, request.DateFrom, request.DateTo);
        }
    }
}
