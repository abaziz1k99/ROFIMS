using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetSupernumeraryListPaginatedRequest(
    List<int>? OrgIds,
    int? MemberTypeId,
    int? RankId,
    int? TradeId,
    DateOnly? JoiningDateFrom,
    DateOnly? JoiningDateTo,
    DateOnly? JoiningDateInRABFrom,
    DateOnly? JoiningDateInRABTo,
    Pagination Pagination,
    string? ServiceId = null,
    string? RabId = null,
    string? NameEnglish = null,
    int? CorpsId = null,
    int? PermanentDistrictType = null,
    int? WifePermanentDistrictType = null
) : IRequest<(List<EmployeeList> Items, int TotalCount)>
{
    /// <summary>
    /// Server-resolved identity user id used to restrict the result to the caller's allowed
    /// member types and accessible org-tree nodes. Set by the controller from JWT claims;
    /// the client-sent value (if any) is ignored.
    /// </summary>
    public string? CurrentUserId { get; init; }
}
