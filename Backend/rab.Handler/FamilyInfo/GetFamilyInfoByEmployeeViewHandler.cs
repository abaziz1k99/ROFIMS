using Interfaces;
using MediatR;
using Queries.FamilyInfo;
using rab.Models;

namespace Handler.FamilyInfo;

public class GetFamilyInfoByEmployeeViewHandler : IRequestHandler<GetFamilyInfoByEmployeeView, List<FamilyInfoByEmployeeView>>
{
    private readonly IFamilyInfoByEmployeeViewQuery _query;

    public GetFamilyInfoByEmployeeViewHandler(IFamilyInfoByEmployeeViewQuery query)
    {
        _query = query;
    }

    public async Task<List<FamilyInfoByEmployeeView>> Handle(GetFamilyInfoByEmployeeView request, CancellationToken cancellationToken)
    {
        return await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
    }
}
