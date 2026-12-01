using Interfaces;
using MediatR;
using Queries.DisciplineInfo;
using rab.Models;

namespace Handler.DisciplineInfo;

public class GetDisciplineInfoByEmployeeViewHandler : IRequestHandler<GetDisciplineInfoByEmployeeView, List<DisciplineInfoByEmployeeView>>
{
    private readonly IDisciplineInfoByEmployeeViewQuery _query;

    public GetDisciplineInfoByEmployeeViewHandler(IDisciplineInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<DisciplineInfoByEmployeeView>> Handle(GetDisciplineInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
