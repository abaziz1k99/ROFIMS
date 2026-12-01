using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.Posting;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.Posting;

public class ApprovePostingOrderHandler : IRequestHandler<ApprovePostingOrderRequest, ResultViewModel>
{
    private readonly IPostingOrderService _service;

    public ApprovePostingOrderHandler(IPostingOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(ApprovePostingOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.ApprovePostingOrderAsync(
                request.Id,
                request.ApprovalNote,
                request.ApprovedBy,
                cancellationToken);
        }
        catch (Exception ex)
        {
            return new ResultViewModel { StatusCode = 500, Description = ex.Message };
        }
    }
}
