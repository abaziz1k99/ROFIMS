using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveOfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveOfficeOrder;

public class CancelExBdLeaveOfficeOrderHandler : IRequestHandler<CancelExBdLeaveOfficeOrderRequest, ResultViewModel>
{
    private readonly IExBdLeaveOfficeOrderService _service;

    public CancelExBdLeaveOfficeOrderHandler(IExBdLeaveOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CancelExBdLeaveOfficeOrderRequest request, CancellationToken cancellationToken)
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
