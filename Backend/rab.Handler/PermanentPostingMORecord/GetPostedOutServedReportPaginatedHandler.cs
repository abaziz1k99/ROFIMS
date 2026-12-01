using MediatR;
using Interfaces;
using Queries.PermanentPostingMORecord;
using ViewModels;

namespace Handler.PermanentPostingMORecord
{
    public class GetPostedOutServedReportPaginatedHandler
        : IRequestHandler<GetPostedOutServedReportPaginated, (List<PostedOutServedReportDto> Items, int TotalCount)>
    {
        private readonly IPermanentPostingMORecord _repo;
        public GetPostedOutServedReportPaginatedHandler(IPermanentPostingMORecord repo) => _repo = repo;

        public async Task<(List<PostedOutServedReportDto> Items, int TotalCount)> Handle(
            GetPostedOutServedReportPaginated request, CancellationToken cancellationToken)
        {
            try
            {
                return await _repo.GetPostedOutServedReportPaginatedAsync(
                    request.Pagination, request.Search, request.DateFrom, request.DateTo,
                    request.RankId, request.PresentUnitId);
            }
            catch (Exception) { throw; }
        }
    }
}
