using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.Posting;

public class CancelPostingOrderHandler : IRequestHandler<CancelPostingOrderRequest, ResultViewModel>
{
    private readonly IPostingOrderService _service;

    public CancelPostingOrderHandler(IPostingOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CancelPostingOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.CancelPostingOrderAsync(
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
