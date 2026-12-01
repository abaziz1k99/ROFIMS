using Interfaces;
using MediatR;
using Queries.PromotionInfo;
using rab.Models;

namespace Handler.PromotionInfo;

public class GetPromotionInfoByEmployeeViewHandler : IRequestHandler<GetPromotionInfoByEmployeeView, List<PromotionInfoByEmployeeView>>
{
    private readonly IPromotionInfoByEmployeeViewQuery _query;

    public GetPromotionInfoByEmployeeViewHandler(IPromotionInfoByEmployeeViewQuery query) => _query = query;

    public async Task<List<PromotionInfoByEmployeeView>> Handle(GetPromotionInfoByEmployeeView request, CancellationToken cancellationToken)
        => await _query.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
}
