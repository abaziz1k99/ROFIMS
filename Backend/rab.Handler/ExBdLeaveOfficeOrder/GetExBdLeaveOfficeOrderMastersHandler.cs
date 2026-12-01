using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Interfaces;
using MediatR;
using Queries.ExBdLeaveOfficeOrder;
using ViewModels;

namespace Handler.ExBdLeaveOfficeOrder;

public class GetExBdLeaveOfficeOrderMastersHandler : IRequestHandler<GetExBdLeaveOfficeOrderMastersRequest, List<ExBdLeaveOfficeOrderDto>>
{
    private readonly IExBdLeaveOfficeOrderService _service;

    public GetExBdLeaveOfficeOrderMastersHandler(IExBdLeaveOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<List<ExBdLeaveOfficeOrderDto>> Handle(GetExBdLeaveOfficeOrderMastersRequest request, CancellationToken cancellationToken)
    {
        return await _service.GetOfficeOrdersAsync(cancellationToken);
    }
}
