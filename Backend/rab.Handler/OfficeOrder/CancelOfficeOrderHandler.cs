using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.OfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.OfficeOrder;

public class CancelOfficeOrderHandler : IRequestHandler<CancelOfficeOrderRequest, ResultViewModel>
{
    private readonly IOfficeOrderService _service;

    public CancelOfficeOrderHandler(IOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CancelOfficeOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.CancelOfficeOrderAsync(
                request.Id,
                request.CancelReason,
                request.CancelledBy,
                cancellationToken);
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
