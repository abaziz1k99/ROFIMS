using MediatR;
using rab.Models;

namespace Queries.EmployeeInfo;

public record GetEmployeeListRequest(
    List<int> OrgIds,
    int MemberTypeId
) : IRequest<List<EmployeeList>>;
