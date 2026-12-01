using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.EmployeeInfo;

public record GetEmployeesByPostingStatusPaginatedRequest(
    string PostingStatus,
    Pagination Pagination,
    List<int>? OrgIds = null,
    int? MemberTypeId = null,
    int? RankId = null,
    int? TradeId = null,
    string? ServiceId = null,
    string? RabId = null,
    string? NameEnglish = null,
    int? CorpsId = null,
    int? PermanentDistrictType = null,
    int? WifePermanentDistrictType = null
) : IRequest<(List<EmployeeList> Items, int TotalCount)>;
