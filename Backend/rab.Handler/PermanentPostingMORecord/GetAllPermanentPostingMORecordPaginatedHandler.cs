using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;
using ViewModels;

namespace Handler.PermanentPostingMORecord
{
    public class GetAllPermanentPostingMORecordPaginatedHandler
        : IRequestHandler<GetAllPermanentPostingMORecordPaginated, (List<PermanentPostingMORecordDto> Items, int TotalCount)>
    {
        private readonly IPermanentPostingMORecord _repo;
        public GetAllPermanentPostingMORecordPaginatedHandler(IPermanentPostingMORecord repo) => _repo = repo;

        public async Task<(List<PermanentPostingMORecordDto> Items, int TotalCount)> Handle(
            GetAllPermanentPostingMORecordPaginated request, CancellationToken cancellationToken)
        {
            try
            {
                return await _repo.GetAllWithEmployeePaginatedAsync(
                    request.Pagination, request.Search, request.DateFrom, request.DateTo);
            }
            catch (Exception) { throw; }
        }
    }
}
