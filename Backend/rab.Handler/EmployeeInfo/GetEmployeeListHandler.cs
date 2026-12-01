using Interfaces;
using MediatR;
using Queries.EmployeeInfo;
using rab.Models;

namespace Handler.EmployeeInfo;

public class GetEmployeeListHandler
    : IRequestHandler<GetEmployeeListRequest, List<EmployeeList>>
{
    private readonly IEmployeeListQuery _query;

    public GetEmployeeListHandler(IEmployeeListQuery query)
    {
        _query = query;
    }

    public async Task<List<EmployeeList>> Handle(
        GetEmployeeListRequest request,
        CancellationToken cancellationToken)
    {
        return await _query.GetByOrgIdsAndMemberTypeAsync(
            request.OrgIds,
            request.MemberTypeId,
            cancellationToken);
    }
}
