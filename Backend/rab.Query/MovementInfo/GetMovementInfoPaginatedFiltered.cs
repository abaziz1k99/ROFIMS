using MediatR;
using ViewModels;

namespace Queries.MovementInfo;

/// <summary>
/// Gets the movement list with optional filter and server-side pagination.
/// Filter: SearchText (LetterNo contains), MoveOrderType, DateFrom/DateTo (LetterDate range,
/// falling back to CreatedDate when LetterDate is null).
/// </summary>
public record GetMovementInfoPaginatedFiltered(
    Pagination Pagination,
    MovementInfoFilterRequest Filter
) : IRequest<(List<rab.Models.MovementInfo> Items, int TotalCount)>
{
    /// <summary>JWT user id; when set, the handler restricts the list to movements
    /// issued by a unit inside the caller's access scope (CurrentUnitId). Empty
    /// scope (no access rows) = full access = no restriction.</summary>
    public string? CurrentUserId { get; init; }
}
