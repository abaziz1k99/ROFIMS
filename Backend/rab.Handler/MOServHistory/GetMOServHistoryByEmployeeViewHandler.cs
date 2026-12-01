using Interfaces;
using MediatR;
using Queries.MOServHistory;
using rab.Models;

namespace Handler.MOServHistory;

public class GetMOServHistoryByEmployeeViewHandler : IRequestHandler<GetMOServHistoryByEmployeeView, List<MOServHistoryByEmployeeView>>
{
    private readonly IMOServHistoryByEmployeeViewQuery _query;

    public GetMOServHistoryByEmployeeViewHandler(IMOServHistoryByEmployeeViewQuery query) => _query = query;

    public async Task<List<MOServHistoryByEmployeeView>> Handle(GetMOServHistoryByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
