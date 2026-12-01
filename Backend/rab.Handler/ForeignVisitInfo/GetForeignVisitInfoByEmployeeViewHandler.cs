using Interfaces;
using MediatR;
using Queries.ForeignVisitInfo;
using rab.Models;

namespace Handler.ForeignVisitInfo;

public class GetForeignVisitInfoByEmployeeViewHandler : IRequestHandler<GetForeignVisitInfoByEmployeeView, List<ForeignVisitInfoByEmployeeView>>
{
    private readonly IForeignVisitInfoByEmployeeViewQuery _query;

    public GetForeignVisitInfoByEmployeeViewHandler(IForeignVisitInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<ForeignVisitInfoByEmployeeView>> Handle(GetForeignVisitInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
