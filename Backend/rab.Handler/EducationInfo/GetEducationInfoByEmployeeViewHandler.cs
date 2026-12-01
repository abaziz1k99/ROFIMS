using Interfaces;
using MediatR;
using Queries.EducationInfo;
using rab.Models;

namespace Handler.EducationInfo;

public class GetEducationInfoByEmployeeViewHandler : IRequestHandler<GetEducationInfoByEmployeeView, List<EducationInfoByEmployeeView>>
{
    private readonly IEducationInfoByEmployeeViewQuery _query;

    public GetEducationInfoByEmployeeViewHandler(IEducationInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<EducationInfoByEmployeeView>> Handle(GetEducationInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
