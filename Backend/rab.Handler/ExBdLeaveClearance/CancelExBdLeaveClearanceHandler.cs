using System;
using System.Threading;
using System.Threading.Tasks;
using Commands.ExBdLeaveClearance;
using Interfaces;
using MediatR;
using ViewModels;

namespace Handler.ExBdLeaveClearance;

public class CancelExBdLeaveClearanceHandler : IRequestHandler<CancelExBdLeaveClearanceRequest, ResultViewModel>
{
    private readonly IExBdLeaveClearanceService _service;

    public CancelExBdLeaveClearanceHandler(IExBdLeaveClearanceService service)
    {
        _service = service;
    }

    public async Task<ResultViewModel> Handle(CancelExBdLeaveClearanceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return await _service.CancelClearanceAsync(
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
