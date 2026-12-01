using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveOfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveOfficeOrder;

public class ApproveExBdLeaveOfficeOrderHandler : IRequestHandler<ApproveExBdLeaveOfficeOrderRequest, ResultViewModel>
{
    private readonly IExBdLeaveOfficeOrderService _service;

    public ApproveExBdLeaveOfficeOrderHandler(IExBdLeaveOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(ApproveExBdLeaveOfficeOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.ApproveOfficeOrderAsync(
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
