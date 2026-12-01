using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.OfficeOrder;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.OfficeOrder;

public class ApproveOfficeOrderHandler : IRequestHandler<ApproveOfficeOrderRequest, ResultViewModel>
{
    private readonly IOfficeOrderService _service;

    public ApproveOfficeOrderHandler(IOfficeOrderService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(ApproveOfficeOrderRequest request, CancellationToken cancellationToken)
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
