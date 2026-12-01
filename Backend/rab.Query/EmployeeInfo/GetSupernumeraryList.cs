using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

public record GetSupernumeraryListRequest(
    List<int>? OrgIds,
    int? MemberTypeId,
    int? RankId,
    int? TradeId,
    DateOnly? JoiningDateFrom,
    DateOnly? JoiningDateTo,
    DateOnly? JoiningDateInRABFrom,
    DateOnly? JoiningDateInRABTo,
    DateOnly? CreatedDateFrom,
    DateOnly? CreatedDateTo
) : IRequest<List<EmployeeList>>
{
    /// <summary>
    /// Multi-select Member Type filter. The Supernumerary List and New Joinee Sending Notesheet
    /// screens use a multiselect and post <c>memberTypeIds</c>; the single <see cref="MemberTypeId"/>
    /// above is kept for the callers that still send one id (org-tree / organogram member counts).
    /// When both are supplied this list wins.
    /// </summary>
    public List<int>? MemberTypeIds { get; init; }

    /// <summary>
    /// Server-resolved identity user id used to restrict the result to the caller's allowed member types.
    /// Set by the controller from JWT claims; the client-sent value (if any) is ignored.
    /// </summary>
    public string? CurrentUserId { get; init; }
}
