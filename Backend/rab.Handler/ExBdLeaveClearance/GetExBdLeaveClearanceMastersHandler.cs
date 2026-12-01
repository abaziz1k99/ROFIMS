using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.ExBdLeaveClearance;
using ViewModels;

namespace Handler.ExBdLeaveClearance;

public class GetExBdLeaveClearanceMastersHandler : IRequestHandler<GetExBdLeaveClearanceMastersRequest, List<ExBdLeaveClearanceDto>>
{
    private readonly IExBdLeaveClearanceService _service;

    public GetExBdLeaveClearanceMastersHandler(IExBdLeaveClearanceService service)
    {
        _service = service;
    }

    public async Task<List<ExBdLeaveClearanceDto>> Handle(GetExBdLeaveClearanceMastersRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetClearancesAsync(cancellationToken);
    }
}
