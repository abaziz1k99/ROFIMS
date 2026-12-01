using MediatR;
using ViewModels;

namespace Queries.PermanentPostingMORecord
{
    public record GetAllPermanentPostingMORecordPaginated(
        Pagination Pagination,
        string Search = null,
        DateOnly? DateFrom = null,
        DateOnly? DateTo = null
    ) : IRequest<(List<PermanentPostingMORecordDto> Items, int TotalCount)>;
}
