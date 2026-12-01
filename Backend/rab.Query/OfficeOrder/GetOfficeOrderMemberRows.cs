using MediatR;
using ViewModels;

namespace Queries.OfficeOrder;

/// <summary>Office orders expanded to one row per member (member-wise office order list), server-side paged.</summary>
public record GetOfficeOrderMemberRowsRequest : IRequest<OfficeOrderMemberRowsPage>
{
    public Pagination Pagination { get; init; } = new();
    public OfficeOrderMemberRowFilter Filter { get; init; } = new();
    /// <summary>Also return the dropdown options (Letter No / NoteSheet / Mother Organization) — first load only.</summary>
    public bool IncludeOptions { get; init; }

    /// <summary>JWT user id — scopes the orders to the user's accessible member types (same as the order list).</summary>
    public string CurrentUserId { get; init; }
}
