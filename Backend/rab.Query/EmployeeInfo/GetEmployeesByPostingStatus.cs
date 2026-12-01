using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

public record GetEmployeesByPostingStatusRequest(
    string PostingStatus,
    List<int>? OrgIds = null,
    int? MemberTypeId = null,
    int? RankId = null,
    int? TradeId = null
) : IRequest<List<EmployeeList>>;
