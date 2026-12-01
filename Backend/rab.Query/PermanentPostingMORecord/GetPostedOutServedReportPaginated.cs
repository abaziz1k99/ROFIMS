using MediatR;
using ViewModels;

namespace Queries.PermanentPostingMORecord
{
    public record GetPostedOutServedReportPaginated(
        Pagination Pagination,
        string Search = null,
        DateOnly? DateFrom = null,
        DateOnly? DateTo = null,
        int? RankId = null,
        int? PresentUnitId = null
    ) : IRequest<(List<PostedOutServedReportDto> Items, int TotalCount)>;
}
