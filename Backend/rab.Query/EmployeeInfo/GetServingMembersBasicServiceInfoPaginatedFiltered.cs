using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.EmployeeInfo;

/// <summary>
/// Gets basic service information of serving members with optional filter and server-side pagination.
/// </summary>
public record GetServingMembersBasicServiceInfoPaginatedFiltered(
    Pagination Pagination,
    ServingMemberFilterRequest Filter
) : IRequest<(List<EmployeeServiceOverview> Items, int TotalCount)>
{
    /// <summary>Server-resolved identity user id (set by controller from JWT) used for member-type access scoping.</summary>
    public string? CurrentUserId { get; init; }
}
